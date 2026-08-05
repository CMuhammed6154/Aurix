import type { ReactNode } from 'react'
import { sinifBirlestir } from '../../utils/sinifBirlestir'

type Props = {
  children: ReactNode
  className?: string
}

function ContentArea({ children, className }: Props) {
  return <main className={sinifBirlestir('ax-content', className)}>{children}</main>
}

type PageHeaderProps = {
  baslik: string
  aciklama?: string
  aksiyonlar?: ReactNode
  className?: string
}

function PageHeader({ baslik, aciklama, aksiyonlar, className }: PageHeaderProps) {
  return (
    <div className={sinifBirlestir('ax-page__header', className)}>
      <div>
        <h1>{baslik}</h1>
        {aciklama && <p>{aciklama}</p>}
      </div>
      {aksiyonlar}
    </div>
  )
}

type PageProps = {
  children: ReactNode
  className?: string
}

function Page({ children, className }: PageProps) {
  return <div className={sinifBirlestir('ax-page', className)}>{children}</div>
}

export { ContentArea, PageHeader, Page }
export default ContentArea
