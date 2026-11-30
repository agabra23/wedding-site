import { Navigate, Route, Routes } from 'react-router-dom'
import Layout from './components/Layout'
import Home from './pages/Home'
import Faq from './pages/Faq'
import Registry from './pages/Registry'
import Rsvp from './pages/Rsvp'
import Travel from './pages/Travel'
import NotFound from './pages/NotFound'
import Admin from './pages/Admin'
import EntryGate from './components/EntryGate'
import RequireAdmin from './components/RequireAdmin'
import Landing from './pages/Landing'
import { useSession } from './auth/session'

// Landing-page mode: no nav, no auth gate, just the Landing page.
const LANDING_PAGE = import.meta.env.VITE_LANDING_PAGE === 'true'

export default function App() {
  const { token } = useSession()
  if (LANDING_PAGE) return <Landing />
  // Signed out: reset the URL to home (replace, so Back can't return to a gated page)
  // so that signing in always lands on `/`.
  if (!token)
    return (
      <>
        <Navigate to="/" replace />
        <EntryGate />
      </>
    )
  return (
    <Routes>
      <Route element={<Layout />}>
        <Route index element={<Home />} />
        <Route path="faq" element={<Faq />} />
        <Route path="registry" element={<Registry />} />
        <Route path="rsvp" element={<Rsvp />} />
        <Route
          path="admin"
          element={
            <RequireAdmin>
              <Admin />
            </RequireAdmin>
          }
        />
        <Route path="travel" element={<Travel />} />
        <Route path="*" element={<NotFound />} />
      </Route>
    </Routes>
  )
}
