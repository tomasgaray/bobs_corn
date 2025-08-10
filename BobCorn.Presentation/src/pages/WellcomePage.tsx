import { useEffect, useState } from "react";
import { useClient } from "../hooks/useClient";
import { useNavigate } from "react-router-dom";

function WellcomePage(){
    const [email, setEmail] = useState<string>("");
    const { signup, loggedIn } = useClient();

     const navigate = useNavigate();

     useEffect(()=>{
        loggedIn && navigate('/home')
    }, [loggedIn])

    
    const handleGoAhead = async () =>{
        if(!email)return;
        await signup(email);
    }

  return (
        <>
          <div className="min-h-[calc(100vh-300px)] px-6 py-6 justify-center content-center flex flex-col items-center">
            <h1 className='bg-linear-to-r from-rose-500 to-violet-500 bg-clip-text text-5xl font-extrabold text-transparent'>!Hi there!</h1>
            <h3>Please type your email to continue</h3>

            <div className="max-w-sm mx-auto mt-5 mb-5">
                <input
                    type="email"
                    id="email"
                    name="email"
                    placeholder="example@example.com"
                    onChange={(e)=>{
                        setEmail(e.target.value);
                    }}
                    className="w-full shadow-sm px-4 py-2 border border-gray-300 rounded-md shadow-sm focus:outline-none focus:ring-2 focus:ring-blue-500 focus:border-blue-500"
                />
            </div>

            <h2>!Be careful if you enter your email incorrectly, you might end up giving the corn to someone else!</h2>

            <button 
                className={"px-6 py-2 shadow-sm  rounded-lg text-white mt-5 bg-linear-to-r  " + (!email ? 'from-slate-300 to-gray-300' : ' from-slate-600 to-gray-500')}
                disabled={!email}
                onClick={handleGoAhead}>
                Go ahead
            </button>

          </div>
        </>
  );
};

export default WellcomePage;