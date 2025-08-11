import type { Item } from "../interfaces/item";
import Button from "./Button";

function ItemCard({ item, onSelect }: { item: Item, onSelect: (item: Item) => void }) {
  return (
    <div className="bg-white rounded-lg shadow-xl p-4 text-center">
      <img
        src={item.photoUrl}
        alt={item.name}
        className="mx-auto mb-4 w-80 h-80 object-cover rounded"
      />
      <h3 className="text-lg font-semibold">{item.name}</h3>
      <p className="text-slate-400 font-bold">${item.price}</p>
      <Button onClick={() => onSelect(item)} label={"Buy"} />
    </div>
  );
}

export default ItemCard;