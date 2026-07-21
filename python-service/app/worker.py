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

    query = body.decode("utf-8")
    correlation_id = properties.correlation_id

    print(
        f"Searching for: {query} (correlation_id: {correlation_id})"
    )

    try:
        results = engine.search(
            query
        )

        response = {
            "results": results,
            "query": query,
            "status": "success"
        }

        rabbit.publish_response(
            response,
            correlation_id=correlation_id
        )

        # Acknowledge the message after successful processing
        rabbit.acknowledge_message(method.delivery_tag)

        print(
            f"Search completed for: {query}"
        )

    except Exception as e:
        print(
            f"Error processing search: {e}"
        )

        # Send error response
        error_response = {
            "results": [],
            "query": query,
            "status": "error",
            "error": str(e)
        }

        rabbit.publish_response(
            error_response,
            correlation_id=correlation_id
        )

        # Still acknowledge to prevent requeue loops
        rabbit.acknowledge_message(method.delivery_tag)



rabbit.consume(
    process_message
)
