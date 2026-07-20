from scrapy.crawler import CrawlerProcess

from crawler import QuotesSpider



def run():

    process = CrawlerProcess(

        settings={

            "FEEDS": {

                "data/documents.csv": {

                    "format": "csv",

                    "overwrite": True

                }

            }

        }

    )


    process.crawl(
        QuotesSpider
    )


    process.start()



if __name__ == "__main__":

    run()