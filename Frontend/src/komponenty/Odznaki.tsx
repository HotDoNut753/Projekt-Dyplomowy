import { Etykiety_Priorytetow, Etykiety_Statusow, Kolory_Priorytetow, Kolory_Statusow } from '../api/Etykiety';
import type { Priorytet_Zgloszenia, Status_Zgloszenia } from '../api/Typy';

export function Odznaka_Statusu({ Status }: { Status: Status_Zgloszenia }) {
  return (
    <span
      className={`odznaka odznaka-status${Status === 'W_Realizacji' ? ' pulsuje' : ''}`}
      style={{ '--kolor-odznaki': Kolory_Statusow[Status] } as React.CSSProperties}
    >
      {Etykiety_Statusow[Status]}
    </span>
  );
}

export function Odznaka_Priorytetu({ Priorytet }: { Priorytet: Priorytet_Zgloszenia }) {
  return (
    <span
      className="odznaka odznaka-priorytet"
      style={{ '--kolor-odznaki': Kolory_Priorytetow[Priorytet] } as React.CSSProperties}
    >
      {Etykiety_Priorytetow[Priorytet]}
    </span>
  );
}
