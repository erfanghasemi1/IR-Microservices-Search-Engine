import scrapy


class WikipediaSpider(scrapy.Spider):

    name = "wikipedia"

    allowed_domains = [
        "en.wikipedia.org"
    ]

    start_urls = [
        "https://en.wikipedia.org/wiki/Artificial_intelligence"
    ]


    custom_settings = {

        "DEPTH_LIMIT": 2,

        "CLOSESPIDER_PAGECOUNT": 100

    }


    def parse(self, response):

        title = response.css(
            "h1#firstHeading"
        ).xpath("string(.)").get()


        paragraphs = response.css(
            "div.mw-parser-output p ::text"
        ).getall()


        content = " ".join(
            paragraphs
        ).strip()


        if title and content:

            yield {

                "title": title.strip(),

                "content": content

            }


        links = response.css(
            "a::attr(href)"
        ).getall()


        for link in links:

            if link.startswith("/wiki/"):

                if ":" not in link:

                    yield response.follow(
                        link,
                        callback=self.parse
                    )