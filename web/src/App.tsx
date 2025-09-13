import { HashRouter, Route, Routes } from "react-router"
import AuthLayout from "./components/layout/auth/layout"
import HomeLayout from "./components/layout/home/layout"
import Login from "./pages/login"
import Products from "./pages/products"
import { protectedRoutes, unprotectedRoutes } from "./config/routes"
import Category from "./pages/category"

function App() {

  return (
    <HashRouter>
      <Routes>
        <Route path={unprotectedRoutes.ROOT} element={<AuthLayout />}>
          <Route path={unprotectedRoutes.LOGIN} element={<Login />} />
        </Route>
        <Route path={protectedRoutes.ROOT} element={<HomeLayout />}>
          <Route path={protectedRoutes.PRODUCTS} element={<Products />} />
          <Route path={protectedRoutes.CATEGORY} element={<Category />} />
        </Route>
      </Routes>
    </HashRouter>
  )
}

export default App
