import { useEffect, useState } from "react";
import type { Item } from "../interfaces/item";
import ItemCard from "../components/ItemCard";
import Button from "../components/Button";

function BuyItemPage(){
  const [items, setItems] = useState<Item[]>([]);
  const [loading, setLoading] = useState<boolean>(false);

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
      setLoading(false);
  }

  const onSelect = (item: Item)=>{
    console.log("Item selected", item);
  }
    
  function renderItems(){

    if(loading){
      return <>loading...</>
    }
    if(items.length ==0){
      return <>
        <h1>It looks like we could not load some content. Please try again</h1>
        <Button onClick={() => getItems()} label={"Refresh"} />

      </>
    }
    if(items.length === 1) {
        return <ItemCard item={items[0]} onSelect={onSelect} />
    }
    return <div className="flex flex-row gap-6">
        {items.map((item) => (
            <ItemCard key={item.itemId} item={item} onSelect={onSelect} />
        ))}
    </div>
  }

  return (
     <>
        <div className="justify-center content-center flex flex-col items-center">       
           <h1 className='bg-linear-to-r from-rose-500 to-violet-500 bg-clip-text text-5xl font-extrabold text-transparent mb-8'>Please select an item</h1>
          {renderItems()}
        </div>
    </>
  );
};

export default BuyItemPage;