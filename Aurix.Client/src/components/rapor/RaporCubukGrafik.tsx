type Nokta = { etiket: string; deger: number }

/** Kütüphanesiz basit çubuk grafik (CSS). null/[] güvenli. */
function RaporCubukGrafik({
  baslik,
  veri,
}: {
  baslik: string
  veri: Nokta[] | null | undefined
}) {
  const guvenli = Array.isArray(veri) ? veri : []
  const max = Math.max(...guvenli.map((v) => Number(v.deger) || 0), 1)
  return (
    <div className="ax-form-card" style={{ padding: '1rem' }}>
      <h3 className="ax-form-section__title">{baslik}</h3>
      {guvenli.length === 0 ? (
        <p className="ax-text-muted">Bu dönem için grafik verisi yok.</p>
      ) : (
        <div style={{ display: 'flex', flexDirection: 'column', gap: '0.5rem' }}>
          {guvenli.map((n, i) => {
            const deger = Number(n.deger) || 0
            return (
              <div key={`${n.etiket || 'n'}-${i}`}>
                <div
                  style={{
                    display: 'flex',
                    justifyContent: 'space-between',
                    fontSize: '0.85rem',
                    marginBottom: 2,
                  }}
                >
                  <span>{n.etiket || '—'}</span>
                  <span>
                    {deger.toLocaleString('tr-TR', {
                      minimumFractionDigits: 0,
                      maximumFractionDigits: 2,
                    })}
                  </span>
                </div>
                <div
                  style={{
                    height: 8,
                    background: 'var(--ax-border, #e5e7eb)',
                    borderRadius: 4,
                    overflow: 'hidden',
                  }}
                >
                  <div
                    style={{
                      width: `${Math.round((deger / max) * 100)}%`,
                      height: '100%',
                      background: 'var(--ax-primary, #1e3a5f)',
                      borderRadius: 4,
                    }}
                  />
                </div>
              </div>
            )
          })}
        </div>
      )}
    </div>
  )
}

export default RaporCubukGrafik
