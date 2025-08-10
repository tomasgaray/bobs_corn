import type { Item } from "../interfaces/item";

function ItemCard({ item, onSelect }: { item: Item, onSelect: (item: Item) => void }) {
  return (
    <div className="bg-white rounded-lg shadow-md p-4 text-center">
      <img
        src={item.photoUrl}
        alt={item.name}
        className="mx-auto mb-4 w-32 h-32 object-cover rounded"
      />
      <h3 className="text-lg font-semibold">{item.name}</h3>
      <p className="text-blue-600 font-bold">${item.price}</p>
      <button
        onClick={() => onSelect(item)}
        className="bg-blue-500 hover:bg-blue-600 text-white font-semibold py-2 px-4 rounded"
      >
        Comprar
      </button>
    </div>
  );
}

export default ItemCard;