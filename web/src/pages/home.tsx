import { useAuth } from "@/contexts/auth.context";

const Home: React.FC = () => {

  const { userInfo } = useAuth();

  return (
    <div className="flex flex-col items-center justify-center h-full gap-4 w-full">
      Here Table
    </div>
  )
}

export default Home;