import { StrictMode } from 'react';
import { createRoot } from 'react-dom/client';
import { BrowserRouter } from 'react-router-dom';
import Aplikacja from './Aplikacja';
import { Dostawca_Sesji } from './kontekst/Kontekst_Sesji';
import { Dostawca_Powiadomien } from './kontekst/Kontekst_Powiadomien';
import './style/globalne.css';

createRoot(document.getElementById('korzen')!).render(
  <StrictMode>
    <BrowserRouter>
      <Dostawca_Sesji>
        <Dostawca_Powiadomien>
          <Aplikacja />
        </Dostawca_Powiadomien>
      </Dostawca_Sesji>
    </BrowserRouter>
  </StrictMode>,
);
