import re
import string


STOPWORDS = [
    'i', 'me', 'my', 'myself',
    'we', 'our', 'ours',
    'you', 'your',
    'he', 'him',
    'she', 'her',
    'it',
    'the',
    'and',
    'but',
    'if',
    'or',
    'because',
    'as',
    'of',
    'at',
    'by',
    'for',
    'with',
    'about',
    'from',
    'to',
    'in',
    'on',
    'is',
    'are',
    'was',
    'were',
    'be',
    'been',
    'have',
    'has',
    'had',
]

def decontracted(phrase):

    phrase = re.sub(
        r"won't",
        "will not",
        phrase
    )

    phrase = re.sub(
        r"can't",
        "can not",
        phrase
    )

    phrase = re.sub(
        r"n't",
        " not",
        phrase
    )

    phrase = re.sub(
        r"'re",
        " are",
        phrase
    )

    phrase = re.sub(
        r"'s",
        " is",
        phrase
    )

    phrase = re.sub(
        r"'d",
        " would",
        phrase
    )

    phrase = re.sub(
        r"'ll",
        " will",
        phrase
    )

    phrase = re.sub(
        r"'ve",
        " have",
        phrase
    )

    phrase = re.sub(
        r"'m",
        " am",
        phrase
    )

    return phrase

def preprocess_text(sentence):

    sentence = decontracted(sentence)


    sentence = re.sub(
        r'[^\x00-\x7F]+',
        ' ',
        sentence
    )


    sentence = re.sub(
        r'@\w+',
        '',
        sentence
    )


    sentence = sentence.lower()


    sentence = re.sub(
        r'[%s]' % re.escape(string.punctuation),
        ' ',
        sentence
    )


    sentence = re.sub(
        r'[0-9]',
        '',
        sentence
    )


    sentence = re.sub(
        r'\s{2,}',
        ' ',
        sentence
    )


    words = [
        word
        for word in sentence.split()
        if word not in STOPWORDS
    ]


    return " ".join(words)

