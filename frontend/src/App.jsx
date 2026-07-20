import { useState } from "react";
import "./App.css";


function App() {


  const [query, setQuery] = useState("");

  const [results, setResults] = useState([]);


  const search = async () => {


    const response = await fetch(
      "http://localhost:5000/api/search",
      {
        method: "POST",

        headers: {
          "Content-Type": "application/json"
        },

        body: JSON.stringify({
          query: query
        })
      }
    );


    const data = await response.json();


    setResults(
      data.results
    );


  };



  return (

    <div className="container">


      <div className="card">


        <h1>
          IR Search Engine
        </h1>


        <p className="subtitle">
          Search for information JOJO 
        </p>



        <div className="search-box">


          <input

            value={query}

            onChange={
              (e)=>setQuery(e.target.value)
            }

            placeholder="Enter your query..."

          />



          <button onClick={search}>

            Search

          </button>


        </div>



        <div className="results">


          <h2>
            Results
          </h2>



          {
            results.map(
              (item,index)=>(

                <div 
                  className="result-card"
                  key={index}
                >

                  <h3>
                    {item.title}
                  </h3>


                  <p>
                    {item.content}
                  </p>


                  <span>
                    Score: {(item.score * 100).toFixed(2)}%
                  </span>


                </div>

              )
            )
          }



        </div>



      </div>


    </div>

  )

}


export default App;