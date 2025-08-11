import { useEffect, useState } from "react";
import { useClient } from "../hooks/useClient";
import { useNavigate } from "react-router-dom";
import Button from "../components/Button";
import Title from "../components/Title";

function WellcomePage(){
    const [email, setEmail,] = useState<string>("");
    const { signup, loggedIn, loading } = useClient();

     const navigate = useNavigate();

     useEffect(()=>{
        loggedIn && navigate('/home')
    }, [loggedIn])

    
    const handleGoAhead = async () =>{
        if(!email)return;
        await signup(email);
    }

    const handleKeyDown = async (event:React.KeyboardEvent<HTMLInputElement>)=>{
      if (event.key != 'Enter') return;
      if(!email)return;
      await signup(email);
    }

  return ( 
        <>
          <div className="min-h-[calc(100vh-300px)] px-6 py-6 justify-center content-center flex flex-col items-center">
            <Title text={"!Hi there!"}/>
            <h3>Please type your email to continue</h3>

            <div className="max-w-sm mx-auto mt-5 mb-5">
                <input
                    type="email"
                    id="email"
                    name="email"
                    onKeyDown={handleKeyDown}
                    placeholder="example@example.com"
                    onChange={(e)=>{
                        setEmail(e.target.value);
                    }}
                    className="w-full shadow-sm px-4 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"
                />
            </div>

            <h2>!Be careful if you enter your email incorrectly, you might end up giving the corn to someone else!</h2>

            <Button 
                disabled={!email || loading}
                onClick={handleGoAhead}
                label={"Go ahead"}>
            </Button>

          </div>
        </>
  );
};

export default WellcomePage;