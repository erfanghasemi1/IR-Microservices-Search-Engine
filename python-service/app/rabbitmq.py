import json
import pika
import pika.exceptions

from config import (
    RABBITMQ_HOST,
    REQUEST_QUEUE,
    RESPONSE_QUEUE
)


class RabbitMQClient:


    def __init__(self):

        self.connection = None
        self.channel = None



    def connect(self):

        parameters = pika.ConnectionParameters(
            host=RABBITMQ_HOST,
            heartbeat=600,
            blocked_connection_timeout=300
        )


        self.connection = pika.BlockingConnection(
            parameters
        )


        self.channel = (
            self.connection.channel()
        )


        self.channel.queue_declare(
            queue=REQUEST_QUEUE,
            durable=True
        )


        self.channel.queue_declare(
            queue=RESPONSE_QUEUE,
            durable=True
        )


        # Set prefetch to 1 for fair distribution
        self.channel.basic_qos(
            prefetch_count=1
        )


        print("Connected to RabbitMQ")



    def consume(self, callback):

        print(
            "Waiting for search requests..."
        )


        self.channel.basic_consume(

            queue=REQUEST_QUEUE,

            on_message_callback=callback,

            auto_ack=False  # Manual acknowledgment for reliability

        )


        self.channel.start_consuming()



    def publish_response(self, response, correlation_id=None):

        message = json.dumps(
            response
        )

        properties = pika.BasicProperties(
            delivery_mode=2,  # Make message persistent
            content_type='application/json',
            correlation_id=correlation_id
        )


        self.channel.basic_publish(

            exchange="",

            routing_key=RESPONSE_QUEUE,

            properties=properties,

            body=message

        )


        print(
            f"Response sent with correlation_id: {correlation_id}"
        )



    def acknowledge_message(self, delivery_tag):

        """Acknowledge a message after processing"""

        self.channel.basic_ack(
            delivery_tag=delivery_tag
        )



    def close(self):

        if self.connection and self.connection.is_open:

            self.connection.close()
