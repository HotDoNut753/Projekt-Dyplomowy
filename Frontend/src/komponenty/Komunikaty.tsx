import type { ReactNode } from 'react';
import Ikona from './Ikona';

export function Komunikat_Bledu({ Tresc, Ponow }: { Tresc: string; Ponow?: () => void }) {
  return (
    <div className="komunikat komunikat-blad" role="alert">
      <Ikona Nazwa="ostrzezenie" />
      <span>{Tresc}</span>
      {Ponow && (
        <button type="button" className="przycisk przycisk-maly" onClick={Ponow}>
          <Ikona Nazwa="odswiez" Rozmiar={14} /> Spróbuj ponownie
        </button>
      )}
    </div>
  );
}

export function Komunikat_Info({ children }: { children: ReactNode }) {
  return <div className="komunikat komunikat-info">{children}</div>;
}

export function Pusta_Lista({ children }: { children: ReactNode }) {
  return <div className="pusta-lista">{children}</div>;
}
