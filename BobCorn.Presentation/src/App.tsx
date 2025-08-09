import './App.css';

function App() {


    const handleGoAhead = async () =>{
        await populateWeatherData();
    }

    return (
        <div>
            <h1>Hi mates</h1>
            <h2>This is a test example, the famer don't know how to make a post request :(</h2>
            <h3>But we will help him :)</h3>
            <button className='shadow-xl' onClick={handleGoAhead}>Go ahead</button>

        </div>
    );

    async function populateWeatherData() {
        const response = await fetch('weatherforecast');
        if (response.ok) {
            const data = await response.json();
            console.log("data", data)
        }
    }
}

export default App;