type Nokta = { etiket: string; deger: number }

/** Kütüphanesiz basit çubuk grafik (CSS). */
function RaporCubukGrafik({ baslik, veri }: { baslik: string; veri: Nokta[] }) {
  const max = Math.max(...veri.map((v) => v.deger), 1)
  return (
    <div className="ax-form-card" style={{ padding: '1rem' }}>
      <h3 className="ax-form-section__title">{baslik}</h3>
      {veri.length === 0 ? (
        <p className="ax-text-muted">Veri yok</p>
      ) : (
        <div style={{ display: 'flex', flexDirection: 'column', gap: '0.5rem' }}>
          {veri.map((n) => (
            <div key={n.etiket}>
              <div
                style={{
                  display: 'flex',
                  justifyContent: 'space-between',
                  fontSize: '0.85rem',
                  marginBottom: 2,
                }}
              >
                <span>{n.etiket}</span>
                <span>
                  {n.deger.toLocaleString('tr-TR', {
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
                    width: `${Math.round((n.deger / max) * 100)}%`,
                    height: '100%',
                    background: 'var(--ax-primary, #1e3a5f)',
                    borderRadius: 4,
                  }}
                />
              </div>
            </div>
          ))}
        </div>
      )}
    </div>
  )
}

export default RaporCubukGrafik
