# Cuentas y datos de demostración

Fecha de redacción: 06-12-2026

Cuentas para probar ReBloom y para la demo ante el jurado. Todo está en **Santa Cruz de la Sierra** y marcado como dato de prueba (`es_dato_prueba`); la app lo muestra con `esDemo` / `incluyeDatosDemo`. Los precios son **de demostración**, no cotizaciones reales.

## Índice

- [Levantar la app en local y en el celular](#levantar-la-app-en-local-y-en-el-celular)
- [Cómo se cargan](#cómo-se-cargan)
- [Cuentas](#cuentas)
- [Zonas, negocios y centros](#zonas-negocios-y-centros)
- [Precios](#precios)
- [Lotes del seed](#lotes-del-seed)
- [Recorrido para la demo](#recorrido-para-la-demo)

## Levantar la app en local y en el celular

Requisitos: Docker Desktop abierto, `backend/.env` y `frontend/.env` creados desde sus `.env.example`, con `VITE_API_URL=http://localhost:5080` en el del frontend.

Cada comando en su propia terminal, desde la raíz del repositorio:

| Paso | Comando                                                             | Queda en                                                 |
| ---- | ------------------------------------------------------------------- | -------------------------------------------------------- |
| 1    | `docker compose up -d` (o `docker start <contenedor>` si ya existe) | PostgreSQL                                               |
| 2    | `pnpm dev:backend`                                                  | `http://localhost:5080` (Scalar en `/scalar`)            |
| 3a   | `pnpm dev` (solo en la PC)                                          | `http://localhost:5173`                                  |
| 3b   | `pnpm dev:red` (PC y celular)                                       | `https://<ip-de-la-pc>:5173`, la línea `Network` de Vite |

Para apagar: Ctrl+C en cada terminal y `docker compose stop` (o `docker stop <contenedor>`).

**Desde el celular** (paso 3b):

1. El celular y la PC deben estar en la **misma red wifi**.
2. Abre en el celular la URL `Network` que imprime Vite, con `https://`.
3. Acepta el aviso del certificado: es un certificado local, hecho para que la cámara y la ubicación funcionen (solo funcionan en HTTPS).
4. La primera vez, Windows puede pedir permiso para Node en el firewall: permítelo solo en **redes privadas**.

En este modo, el celular solo habla con el frontend. Vite reenvía las llamadas de la API (`/servidor/...`) al backend dentro de la PC, así que el backend no queda expuesto en la red y no hace falta cambiar el CORS. El reenvío solo se activa si `VITE_API_URL` apunta a `localhost`; con `VITE_API_URL` vacía, la app sigue en modo simulado.

## Cómo se cargan

Las crea `backend/Data/SemillaDatos.cs` al arrancar el backend cuando se cumplen las tres condiciones:

1. `DB_INICIALIZAR=true` en `backend/.env`.
2. `SEED_CONTRASENA_DEMO=demo1234`: es la contraseña de todas las cuentas. Usa ese valor: es el mismo que tiene el modo simulado del frontend (`CONTRASENA_DEMO` en `frontend/src/shared/simulado/base.ts`, que la pantalla de entrar muestra cuando no hay `VITE_API_URL`), así las cuentas demo tienen la misma contraseña con y sin backend. En Render se carga el mismo valor en el panel.
3. La base **no tiene usuarios**. Si ya los tiene, el seed no hace nada (no duplica ni actualiza). Para volver a cargarlo en local, usa una base vacía.

## Cuentas

Una cuenta de administración y **tres por actor**. Todas con correo `@demo.bo` y la misma contraseña.

**Contraseña de todas las cuentas: `demo1234`**

| Actor                                | Correo                | Contraseña | Nombre visible                     | Organización                    |
| ------------------------------------ | --------------------- | ---------- | ---------------------------------- | ------------------------------- |
| Administración                       | `admin@demo.bo`       | `demo1234` | Administración ReBloom             | —                               |
| Negocio (GENERATOR)                  | `generador@demo.bo`   | `demo1234` | Tienda Demo Centro                 | Tienda Demo Centro              |
| Negocio (GENERATOR)                  | `generador2@demo.bo`  | `demo1234` | Restaurante Demo Equipetrol        | Restaurante Demo Equipetrol     |
| Negocio (GENERATOR)                  | `generador3@demo.bo`  | `demo1234` | Minimarket Demo Plan 3000          | Minimarket Demo Plan 3000       |
| Reciclador (RECYCLER)                | `reciclador@demo.bo`  | `demo1234` | Reciclador Demo Centro             | —                               |
| Reciclador (RECYCLER)                | `reciclador2@demo.bo` | `demo1234` | Recicladora Demo Villa 1ro de Mayo | —                               |
| Reciclador (RECYCLER)                | `reciclador3@demo.bo` | `demo1234` | Reciclador Demo Plan 3000          | —                               |
| Centro de acopio (COLLECTION_CENTER) | `centro@demo.bo`      | `demo1234` | Acopio Norte                       | Acopio Norte (demo), verificado |
| Centro de acopio (COLLECTION_CENTER) | `centro2@demo.bo`     | `demo1234` | Acopio Sur                         | Acopio Sur (demo)               |
| Centro de acopio (COLLECTION_CENTER) | `centro3@demo.bo`     | `demo1234` | Acopio Plan 3000                   | Acopio Plan 3000 (demo)         |

Las cuentas `admin`, `generador`, `reciclador`, `centro` y `centro2` existían antes y las usan el frontend y otros documentos; no cambies sus correos.

> Esta contraseña es pública a propósito: sirve para que el jurado pruebe la app. Con ella cualquiera puede entrar a la versión desplegada, incluida la cuenta `admin@demo.bo`, así que esas cuentas solo deben tener datos de demostración. Nunca la uses en una cuenta con datos reales.

## Zonas, negocios y centros

Coordenadas aproximadas de cada zona, solo para la demo.

| Zona              | Organización                 | Tipo    | Latitud, longitud  |
| ----------------- | ---------------------------- | ------- | ------------------ |
| Centro            | Tienda Demo Centro           | Negocio | -17.7833, -63.1821 |
| Equipetrol        | Restaurante Demo Equipetrol  | Negocio | -17.7655, -63.1965 |
| Plan 3000         | Minimarket Demo Plan 3000    | Negocio | -17.8268, -63.1275 |
| Equipetrol        | Acopio Norte (demo)          | Centro  | -17.7600, -63.1900 |
| Centro            | Acopio Sur (demo)            | Centro  | -17.8100, -63.1750 |
| Plan 3000         | Acopio Plan 3000 (demo)      | Centro  | -17.8220, -63.1330 |
| Villa 1ro de Mayo | — (zona de la recicladora 2) | —       | —                  |

## Precios

Precios vigentes que carga el seed, en Bs/kg.

| Centro           | PET  | Cartón | Kg mínimos (PET / cartón) |
| ---------------- | ---- | ------ | ------------------------- |
| Acopio Norte     | 1,50 | 0,80   | 5 / 10                    |
| Acopio Sur       | 1,30 | 0,90   | 3 / 5                     |
| Acopio Plan 3000 | 1,40 | 0,70   | 5 / 10                    |

## Lotes del seed

Siete lotes en `PUBLISHED`, con una foto genérica de 48×48 px:

| Negocio                     | Material | Descripción                      | Cantidad | Kg declarados |
| --------------------------- | -------- | -------------------------------- | -------- | ------------- |
| Tienda Demo Centro          | Cartón   | 8 cajas grandes                  | 8 cajas  | 12            |
| Tienda Demo Centro          | PET      | 2 bolsas de botellas             | 2 bolsas | —             |
| Tienda Demo Centro          | Cartón   | 1 saco de cartón suelto          | 1 saco   | 6,5           |
| Restaurante Demo Equipetrol | PET      | 4 bolsas de botellas de refresco | 4 bolsas | 9             |
| Restaurante Demo Equipetrol | Cartón   | Cajas de verduras desarmadas     | 6 cajas  | 7,5           |
| Minimarket Demo Plan 3000   | Cartón   | 2 sacos de cajas de galletas     | 2 sacos  | 10            |
| Minimarket Demo Plan 3000   | PET      | 1 saco de botellas de agua       | 1 saco   | —             |

## Recorrido para la demo

El seed solo deja lotes publicados. Los demás estados se generan usando la app (o `backend/Rebloom.Api.http`) con estas cuentas. Este recorrido deja un ejemplo de cada estado:

| Estado final         | Pasos                                                                                                                                                    |
| -------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `RECEIVED`           | `generador` publica cartón con foto e IA → `reciclador` reserva y recoge → entrega en Acopio Sur → `centro2` recibe todo                                 |
| `PARTIALLY_REJECTED` | `reciclador2` reserva "4 bolsas de botellas de refresco" → recoge 8,6 kg → entrega en Acopio Norte → `centro` acepta 7,4 kg con motivo de rechazo        |
| `DELIVERED`          | `reciclador3` reserva "2 sacos de cajas de galletas" → recoge → entrega en Acopio Plan 3000 (queda en "mis entregas" de `centro3`, pendiente de recibir) |
| `COLLECTED`          | `reciclador` reserva "1 saco de cartón suelto" y lo recoge                                                                                               |
| `RESERVED`           | `reciclador3` reserva "Cajas de verduras desarmadas" (la reserva vence a los 30 minutos y el lote vuelve a `PUBLISHED`)                                  |
| `CLOSED`             | `generador2` publica un lote y lo retira                                                                                                                 |
| `PUBLISHED`          | `generador3` describe "botellas de plástico PET" solo con texto: la IA propone PET y el lote se publica con foto                                         |

Hoy el frontend solo tiene las pantallas del negocio (entrar, registrarse y publicar). Reservar, recoger, entregar y recibir se hacen por la API (Scalar en `http://localhost:5080/scalar` o `backend/Rebloom.Api.http`) hasta que existan sus pantallas.
