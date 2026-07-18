import pandas as pd

import numpy as np

from sklearn.metrics.pairwise import cosine_similarity

from sklearn.feature_extraction.text import TfidfVectorizer

from preprocessing import preprocess_text

from config import DOCUMENTS_FILE


class IRSearchEngine:


    def __init__(self):

        self.documents = None

        self.vectorizer = None

        self.tfidf_matrix = None



    def initialize(self):

        print("Loading documents...")

        self.load_documents()


        print("Preprocessing documents...")

        self.preprocess_documents()


        print("Building TF-IDF index...")

        self.build_index()


        print("IR Engine Ready!")



    def load_documents(self):

        self.documents = pd.read_csv(
            DOCUMENTS_FILE
        )



    def preprocess_documents(self):

        self.documents["normal"] = (
            self.documents["content"]
            .fillna("")
            .map(preprocess_text)
        )



    def build_index(self):

        self.vectorizer = TfidfVectorizer()


        self.tfidf_matrix = (

            self.vectorizer

            .fit_transform(

                self.documents["normal"]

            )

        )


        print(
            "Index shape:",
            self.tfidf_matrix.shape
        )

    
    def search(self, query, limit=5):

        if self.vectorizer is None:
            raise Exception(
                "IR Engine is not initialized"
            )


        processed_query = preprocess_text(query)


        query_vector = (
            self.vectorizer
            .transform(
                [processed_query]
            )
        )


        similarity_scores = cosine_similarity(
            query_vector,
            self.tfidf_matrix
        )[0]


        top_indexes = (
            similarity_scores
            .argsort()[::-1][:limit]
        )


        results = []


        for index in top_indexes:

            score = similarity_scores[index]


            if score == 0:
                continue


            results.append({

                "title": self.documents.iloc[index]["title"],

                "content": self.documents.iloc[index]["content"][:300],

                "score": float(score)

            })


        return results