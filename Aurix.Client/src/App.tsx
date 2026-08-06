import { BrowserRouter } from 'react-router-dom'
import { AuthProvider } from './auth/AuthContext'
import { ToastProvider } from './components/ui'
import { ClientRotalari } from './routes/clientRotalari'
import './styles/theme/index.css'

function App() {
  return (
    <BrowserRouter>
      <AuthProvider>
        <ToastProvider>
          <ClientRotalari />
        </ToastProvider>
      </AuthProvider>
    </BrowserRouter>
  )
}

export default App
