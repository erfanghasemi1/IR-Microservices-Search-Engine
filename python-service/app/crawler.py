import scrapy
import csv


class QuotesSpider(scrapy.Spider):

    name = "quotes"

    start_urls = [
        "https://quotes.toscrape.com/"
    ]


    def parse(self, response):

        quotes = response.css("div.quote")


        for quote in quotes:

            text = quote.css(
                "span.text::text"
            ).get()


            author = quote.css(
                "small.author::text"
            ).get()


            yield {
                "title": author,
                "content": text
            }


        next_page = response.css(
            "li.next a::attr(href)"
        ).get()


        if next_page:

            yield response.follow(
                next_page,
                callback=self.parse
            )