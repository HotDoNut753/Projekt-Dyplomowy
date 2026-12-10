import { useEffect, useRef, type ReactNode } from 'react';
import Ikona from './Ikona';

interface Wlasciwosci {
  Tytul: string;
  Zamknij: () => void;
  children: ReactNode;
  Szerokie?: boolean;
}


export default function Okno_Modalne({ Tytul, Zamknij, children, Szerokie }: Wlasciwosci) {
  const Okno = useRef<HTMLDialogElement>(null);

  useEffect(() => {
    const Element = Okno.current;
    Element?.showModal();
    return () => Element?.close();
  }, []);

  return (
    <dialog
      ref={Okno}
      className={`okno-modalne${Szerokie ? ' szerokie' : ''}`}
      onCancel={(Zdarzenie) => {
        Zdarzenie.preventDefault();
        Zamknij();
      }}
      onClick={(Zdarzenie) => {
        if (Zdarzenie.target === Okno.current) Zamknij();
      }}
    >
      <div className="okno-zawartosc">
        <header className="okno-naglowek">
          <h2>{Tytul}</h2>
          <button type="button" className="przycisk-ikona" onClick={Zamknij} aria-label="Zamknij">
            <Ikona Nazwa="zamknij" />
          </button>
        </header>
        {children}
      </div>
    </dialog>
  );
}

interface Wlasciwosci_Potwierdzenia {
  Tytul: string;
  Tresc: string;
  Potwierdz: () => void;
  Anuluj: () => void;
  Trwa?: boolean;
}

export function Okno_Potwierdzenia({ Tytul, Tresc, Potwierdz, Anuluj, Trwa }: Wlasciwosci_Potwierdzenia) {
  return (
    <Okno_Modalne Tytul={Tytul} Zamknij={Anuluj}>
      <p>{Tresc}</p>
      <div className="przyciski-formularza">
        <button type="button" className="przycisk" onClick={Anuluj} disabled={Trwa}>
          Anuluj
        </button>
        <button type="button" className="przycisk przycisk-niebezpieczny" onClick={Potwierdz} disabled={Trwa}>
          {Trwa ? 'Usuwanie...' : 'Usuń'}
        </button>
      </div>
    </Okno_Modalne>
  );
}
