import { Navigate, Route, Routes } from 'react-router-dom'
import KorumaliRoute from '../components/KorumaliRoute'
import YonetimDuzeni from '../layouts/YonetimDuzeni'
import Dashboard from '../pages/Dashboard'
import Firmalar from '../pages/Firmalar'
import FirmaDetay from '../pages/FirmaDetay'
import YeniFirma from '../pages/YeniFirma'
import SubeDetay from '../pages/SubeDetay'
import SubeForm from '../pages/SubeForm'
import Lisanslar from '../pages/Lisanslar'
import LisansPaketleri from '../pages/LisansPaketleri'
import YeniLisans from '../pages/YeniLisans'
import SistemYoneticileri from '../pages/SistemYoneticileri'
import YeniSistemYoneticisi from '../pages/YeniSistemYoneticisi'
import Guncellemeler from '../pages/Guncellemeler'
import YeniGuncelleme from '../pages/YeniGuncelleme'
import Ayarlar from '../pages/Ayarlar'
import HataLoglari from '../pages/HataLoglari'
import SistemLoglari from '../pages/SistemLoglari'
import Yedekleme from '../pages/Yedekleme'
import Login from '../pages/Login'
import NotFound from '../pages/NotFound'

export function YonetimRotalari() {
  return (
    <Routes>
      <Route path="/" element={<Navigate to="/yonetim" replace />} />
      <Route path="/yonetim/login" element={<Login />} />
      <Route path="/yonetim" element={<KorumaliRoute />}>
        <Route element={<YonetimDuzeni />}>
          <Route index element={<Dashboard />} />
          <Route path="firmalar" element={<Firmalar />} />
          <Route path="firmalar/yeni" element={<YeniFirma />} />
          <Route path="firmalar/detay/:id" element={<FirmaDetay />} />
          <Route path="firmalar/detay/:id/subeler/yeni" element={<SubeForm />} />
          <Route path="firmalar/detay/:id/subeler/:subeId" element={<SubeDetay />} />
          <Route path="firmalar/detay/:id/subeler/:subeId/duzenle" element={<SubeForm />} />
          <Route path="firmalar/duzenle/:id" element={<YeniFirma />} />
          <Route path="lisans-paketleri" element={<LisansPaketleri />} />
          <Route path="lisanslar" element={<Lisanslar />} />
          <Route path="lisanslar/yeni" element={<YeniLisans />} />
          <Route path="lisanslar/duzenle/:id" element={<YeniLisans />} />
          <Route path="sistem-yoneticileri" element={<SistemYoneticileri />} />
          <Route path="sistem-yoneticileri/yeni" element={<YeniSistemYoneticisi />} />
          <Route path="sistem-yoneticileri/duzenle/:id" element={<YeniSistemYoneticisi />} />
          <Route path="guncellemeler" element={<Guncellemeler />} />
          <Route path="guncellemeler/yeni" element={<YeniGuncelleme />} />
          <Route path="guncellemeler/duzenle/:id" element={<YeniGuncelleme />} />
          <Route path="loglar" element={<SistemLoglari />} />
          <Route path="sistem-loglari" element={<SistemLoglari />} />
          <Route path="hata-loglari" element={<HataLoglari />} />
          <Route path="yedekleme" element={<Yedekleme />} />
          <Route path="ayarlar" element={<Ayarlar />} />
          {/* /yonetim/* altındaki tanımsız rotalar — oturum zaten KorumaliRoute ile garanti. */}
          <Route path="*" element={<NotFound />} />
        </Route>
      </Route>
      {/* Üst seviyedeki tüm diğer tanımsız rotalar (örn. /yonetim prefix'i olmayan adresler). */}
      <Route path="*" element={<NotFound />} />
    </Routes>
  )
}
