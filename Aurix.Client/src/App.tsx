import { BrowserRouter } from 'react-router-dom'
import { AuthProvider } from './auth/AuthContext'
import { ClientRotalari } from './routes/clientRotalari'
import './index.css'

function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <ClientRotalari />
      </AuthProvider>
    </BrowserRouter>
  )
}

export default App
