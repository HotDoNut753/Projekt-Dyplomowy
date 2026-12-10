import { useState } from 'react';
import { NavLink, Outlet, useLocation, useNavigate } from 'react-router-dom';
import { Etykiety_Rol } from '../api/Etykiety';
import { useSesja } from '../kontekst/Kontekst_Sesji';
import Ikona, { type Nazwa_Ikony } from './Ikona';

interface Pozycja_Menu {
  Adres: string;
  Etykieta: string;
  Ikona: Nazwa_Ikony;
  Tylko_Admin?: boolean;
}

const Menu: Pozycja_Menu[] = [
  { Adres: '/panel', Etykieta: 'Dashboard', Ikona: 'panel' },
  { Adres: '/zgloszenia', Etykieta: 'Zgłoszenia', Ikona: 'zgloszenia' },
  { Adres: '/urzadzenia', Etykieta: 'Urządzenia', Ikona: 'urzadzenia' },
  { Adres: '/kalendarz', Etykieta: 'Kalendarz', Ikona: 'kalendarz' },
  { Adres: '/profil', Etykieta: 'Mój profil', Ikona: 'profil' },
  { Adres: '/uzytkownicy', Etykieta: 'Użytkownicy', Ikona: 'uzytkownicy', Tylko_Admin: true },
];

export default function Uklad() {
  const { Uzytkownik, Wyloguj, Czy_W_Roli } = useSesja();
  const Nawiguj = useNavigate();
  const Lokalizacja = useLocation();
  const [Menu_Otwarte, Ustaw_Menu_Otwarte] = useState(false);

  const Po_Wylogowaniu = async () => {
    await Wyloguj();
    Nawiguj('/logowanie');
  };

  return (
    <div className={`aplikacja${Menu_Otwarte ? ' menu-otwarte' : ''}`}>
      <aside className="panel-boczny">
        <NavLink to="/panel" className="marka" onClick={() => Ustaw_Menu_Otwarte(false)}>
          <img src="/logo.jpg" alt="twojinformatyk.pl" />
        </NavLink>

        <nav className="nawigacja">
          {Menu.filter((Pozycja) => !Pozycja.Tylko_Admin || Czy_W_Roli('Administrator')).map((Pozycja) => (
            <NavLink key={Pozycja.Adres} to={Pozycja.Adres} onClick={() => Ustaw_Menu_Otwarte(false)}>
              <Ikona Nazwa={Pozycja.Ikona} />
              <span>{Pozycja.Etykieta}</span>
            </NavLink>
          ))}
        </nav>

        <div className="karta-uzytkownika">
          <div className="awatar" aria-hidden="true">
            {Uzytkownik?.Wyswietlana_Nazwa.slice(0, 1).toUpperCase()}
          </div>
          <div>
            <strong>{Uzytkownik?.Wyswietlana_Nazwa}</strong>
            <span>{Uzytkownik && Etykiety_Rol[Uzytkownik.Rola]}</span>
          </div>
          <button type="button" className="przycisk-ikona" onClick={Po_Wylogowaniu} title="Wyloguj" aria-label="Wyloguj">
            <Ikona Nazwa="wyloguj" />
          </button>
        </div>
      </aside>

      <button
        type="button"
        className="przelacznik-menu"
        aria-label="Menu"
        aria-expanded={Menu_Otwarte}
        onClick={() => Ustaw_Menu_Otwarte((Obecne) => !Obecne)}
      >
        <span />
        <span />
        <span />
      </button>


      <main className="obszar-tresci" key={Lokalizacja.pathname}>
        <Outlet />
      </main>
    </div>
  );
}
