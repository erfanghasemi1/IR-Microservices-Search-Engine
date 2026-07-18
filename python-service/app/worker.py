import json

from ir_engine import IRSearchEngine
from rabbitmq import RabbitMQClient



# Initialize IR Engine once
engine = IRSearchEngine()

engine.initialize()



# Initialize RabbitMQ
rabbit = RabbitMQClient()

rabbit.connect()



def process_message(
    channel,
    method,
    properties,
    body
):

    print("Message received")


    request = json.loads(
        body
    )


    query = request.get(
        "query"
    )


    print(
        "Searching for:",
        query
    )


    results = engine.search(
        query
    )


    response = {

        "results": results

    }


    rabbit.publish_response(
        response
    )



rabbit.consume(
    process_message
)