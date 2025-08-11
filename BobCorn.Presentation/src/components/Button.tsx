function Button({ label, disabled , onClick }: { label: string, disabled?: boolean, onClick?: () => void }) {
  
  const handleOnClick = ()=>{
    console.log("Test")
    onClick?.();
  }
  return (
      <button
        onClick={handleOnClick}
        className={"px-6 py-2 shadow-sm  rounded-lg text-white mt-5 bg-linear-to-r  " + (disabled ? 'from-slate-300 to-gray-300' : ' from-pink-400 to-violet-500')}
        disabled={disabled}>
        {label}
      </button>
  );
}

export default Button;