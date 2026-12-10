
export function Spinner({ Rozmiar = 36 }: { Rozmiar?: number }) {
  return (
    <svg className="spinner" width={Rozmiar} height={Rozmiar} viewBox="0 0 50 50" role="img" aria-label="Ładowanie">
      <circle className="spinner-tlo" cx="25" cy="25" r="20" fill="none" strokeWidth="5" />
      <circle className="spinner-luk" cx="25" cy="25" r="20" fill="none" strokeWidth="5" strokeLinecap="round" />
    </svg>
  );
}

export function Ladowanie({ Tekst = 'Wczytywanie danych...' }: { Tekst?: string }) {
  return (
    <div className="ladowanie">
      <Spinner />
      <span>{Tekst}</span>
    </div>
  );
}

export function Ekran_Ladowania() {
  return (
    <div className="ekran-ladowania">
      <Spinner Rozmiar={56} />
    </div>
  );
}


export function Szkielet_Listy({ Wiersze = 5 }: { Wiersze?: number }) {
  return (
    <div className="szkielet" aria-hidden="true">
      {Array.from({ length: Wiersze }, (_, Indeks) => (
        <div key={Indeks} className="szkielet-wiersz" style={{ animationDelay: `${Indeks * 80}ms` }} />
      ))}
    </div>
  );
}
