from pathlib import Path


BASE_DIR = Path(__file__).resolve().parent.parent


DATA_DIR = BASE_DIR / "data"


DOCUMENTS_FILE = DATA_DIR / "documents.csv"


REQUEST_QUEUE = "ir-search-request"

RESPONSE_QUEUE = "ir-search-response"


RABBITMQ_HOST = "localhost"