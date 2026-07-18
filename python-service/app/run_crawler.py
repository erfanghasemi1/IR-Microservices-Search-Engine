from scrapy.crawler import CrawlerProcess

from crawler import WikipediaSpider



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
        WikipediaSpider
    )


    process.start()



if __name__ == "__main__":

    run()