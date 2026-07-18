from dataclasses import dataclass
from typing import List


@dataclass
class Document:

    title: str

    content: str



@dataclass
class SearchResult:

    title: str

    content: str

    score: float



@dataclass
class SearchRequest:

    query: str



@dataclass
class SearchResponse:

    results: List[SearchResult]