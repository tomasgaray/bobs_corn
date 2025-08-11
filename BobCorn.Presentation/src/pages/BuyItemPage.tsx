import { useEffect, useState } from "react";
import type { Item } from "../interfaces/item";
import ItemCard from "../components/ItemCard";
import Button from "../components/Button";
import { useClient } from "../hooks/useClient";
import { showError, showSuccess } from "../components/alert";
import Title from "../components/Title";
import Loading from "../components/Loading";

function BuyItemPage(){
  const [items, setItems] = useState<Item[]>([]);
  const [loading, setLoading] = useState<boolean>(false);
  const {client} = useClient();

  useEffect(()=>{
    getItems();
  }, [])

  async function getItems() {
      setLoading(true);
      const response = await fetch(`/api/item`);
      if (response.ok) {
        const data = await response.json();
        setItems(data);
      }
      else{
        showError("Sorry we could not load the items")
      }
      setLoading(false);
  }

  const buyOneCorn = async (item: Item) =>{
      setLoading(true);

      const request = { itemId: item.itemId, email: client?.email };
      const response = await fetch(`/api/buyCorn`,
        {
          method: 'POST',
          headers: {
            'Content-Type': 'application/json',
            'email': client?.email
          } as HeadersInit,
          body: JSON.stringify(request)
        }
      );
      if (response.ok) {
        showSuccess("Purchase success, thank you!");
      } 
      else if(response.status == 429){
        showError("Too many requests, please try later")
      } 
      setLoading(false);
  }

  function renderItems(){
    if(loading){
      return <Loading/>
    }
    if(items.length ==0){
      return <>
        <h1>It looks like we could not load some content. Please try again</h1>
        <Button onClick={() => getItems()} label={"Refresh"} />

      </>
    }
    if(items.length === 1) {
        return <ItemCard item={items[0]} onSelect={buyOneCorn} />
    }
    return <div className="flex flex-row gap-6">
        {items.map((item) => (
            <ItemCard key={item.itemId} item={item} onSelect={buyOneCorn} />
        ))}
    </div>
  }

  return (
     <>
        <div className="justify-center content-center flex flex-col items-center">       
          <Title text={"Items"}/>
          {renderItems()}
        </div>
    </>
  );
};

export default BuyItemPage;