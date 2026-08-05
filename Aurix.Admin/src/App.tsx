import { ToastProvider } from './components/ui'
import { YonetimRotalari } from './routes/yonetimRotalari'
import './styles/theme/index.css'
import './styles/yonetim.css'

function App() {
  return (
    <ToastProvider>
      <YonetimRotalari />
    </ToastProvider>
  )
}

export default App
