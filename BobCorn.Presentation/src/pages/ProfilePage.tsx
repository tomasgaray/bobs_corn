import { useEffect, useState } from "react";
import Title from "../components/Title";
import type { Profile } from "../interfaces/profile";
import Loading from "../components/Loading";
import { useClient } from "../hooks/useClient";
import { showError } from "../components/alert";

function ProfilePage(){
  const [profile, setProfile] = useState<Profile>();
  const [loading, setLoading] = useState<boolean>();
  const { client } = useClient();
  useEffect(()=>{
    getProfile();
  },[])

  async function getProfile() {
      setLoading(true);
      const response = await fetch(`/api/client/profile?email=${client?.email}`);
      if (response.ok) {
        const data = await response.json();
        setProfile(data);
      }
      else{
        showError("Sorry we could not load the profile")
      }
      setTimeout(() => {
        //TODO just to show the loading :)
        setLoading(false);
        }, 500);
  }


 function renderProfile(){
    if(loading){
      return <Loading/>
    }
    return <div className="overflow-x-auto">
          <table className="min-w-full divide-y divide-gray-200 border border-gray-300 rounded-lg">
            <thead className="bg-yellow-100">
              <tr>
                <th className="px-6 py-3 text-left text-sm font-medium text-yellow-800">Photo</th>
                <th className="px-6 py-3 text-left text-sm font-medium text-yellow-800">Item</th>
                <th className="px-6 py-3 text-left text-sm font-medium text-yellow-800">Quantity</th>
              </tr>
            </thead>
            <tbody className="bg-white divide-y divide-gray-200">
              {(profile?.lines??[]).map((line)=>{
                return  <tr>
                          <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-700"><img
                            src={line.photoUrl}
                            alt={line.name}
                            className="w-10 h-10 object-cover rounded"/>
                          </td>
                          <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-700">{line.name}</td>
                          <td className="px-6 py-4 whitespace-nowrap text-sm text-gray-500">{line.quantity}</td>
                        </tr> 
              })}
            </tbody>
          </table>
        </div>
  }

  return (
    <> 
      <div className="justify-center content-center flex flex-col items-center">       
          <Title text={"My Corns"}/>
          <h4 className="mb-2">{profile?.email}</h4>
          {renderProfile()}
      </div>
    </>
  );
};

export default ProfilePage;