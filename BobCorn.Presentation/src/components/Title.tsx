function Title({ text }: { text: string }) {
  
  return (
      <h1 className='bg-linear-to-r from-rose-500 to-violet-500 bg-clip-text text-5xl font-extrabold text-transparent mb-5'>{text}</h1>
  );
}

export default Title;