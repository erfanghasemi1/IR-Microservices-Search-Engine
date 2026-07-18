from ir_engine import IRSearchEngine



def main():

    engine = IRSearchEngine()

    engine.initialize()


    results = engine.search(
        "artificial intelligence"
    )


    for result in results:

        print("----------------")
        print("Title:", result["title"])
        print("Score:", result["score"])
        print(result["content"])



if __name__ == "__main__":

    main()