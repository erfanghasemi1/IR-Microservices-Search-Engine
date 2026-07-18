import json
import pika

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
            host=RABBITMQ_HOST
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


        print("Connected to RabbitMQ")



    def consume(self, callback):

        print(
            "Waiting for search requests..."
        )


        self.channel.basic_consume(

            queue=REQUEST_QUEUE,

            on_message_callback=callback,

            auto_ack=True

        )


        self.channel.start_consuming()



    def publish_response(self, response):

        message = json.dumps(
            response
        )


        self.channel.basic_publish(

            exchange="",

            routing_key=RESPONSE_QUEUE,

            body=message

        )


        print(
            "Response sent"
        )



    def close(self):

        if self.connection:

            self.connection.close()