# @aurix/ui

Aurix ortak UI design system — Admin ve Client tarafından paylaşılır.

## Yapı

```
src/
  tokens/          colors, typography, spacing
  components/      Button, Input, Modal, Table, Card (+ Table bağımlılıkları)
  styles/          base.css, theme.css
  utils/           sinifBirlestir
  index.ts
```

## Kullanım

```tsx
import { Button, Input, Card, Table, Modal } from '@aurix/ui'
import '@aurix/ui/styles/theme.css'
```

Mevcut uygulamalar `src/components/ui/*` üzerinden re-export eder; sayfa import yolları değişmez.

## Marka

Altın (`--ax-gold-*`) + lacivert (`--ax-navy-*`) tokenları korunur.
