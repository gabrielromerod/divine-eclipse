/**
 * Datos del juego, tomados de la documentación del repositorio (divine-eclipse/docs).
 * Si cambia una regla en los docs, se cambia aquí; ningún componente tiene números propios.
 */
import { USDC } from '../utils/money';

export const GAME = {
  name: 'Divine Eclipse',
  subtitle: 'War of the Pantheons',
  tagline: 'Cuatro panteones. Un pozo compartido. Un solo sobreviviente.',
  closing: 'Mantén el altar. Sobrevive al eclipse.',
  repoUrl: 'https://github.com/gabrielromerod/divine-eclipse',
  event: 'Solana Blitz v11 · MagicBlock',
};

/* ---------- Panteones (colores de docs/art/style-guide.md; el acento de UI es la versión clara) ---------- */
export const PANTHEONS = [
  { key: 'greek', name: 'Griego', accent: '#6FA0FF', cloth: '#315BC0', light: '#AAEEFF' },
  { key: 'egyptian', name: 'Egipcio', accent: '#2BC2CE', cloth: '#117F89', light: '#FFE49B' },
  { key: 'japanese', name: 'Japonés', accent: '#F0657C', cloth: '#BA2943', light: '#FFF1DA' },
  { key: 'inca', name: 'Inca', accent: '#FFB433', cloth: '#FFB433', light: '#76E9CA' },
];

export const pantheonByKey = (key) => PANTHEONS.find((p) => p.key === key);

/* ---------- Clases (docs/04): estadísticas base ---------- */
export const CLASSES = {
  Tanque: { hp: 1250, damage: 60, aps: 0.9, speed: 5.0, range: 2.5 },
  Asesino: { hp: 850, damage: 85, aps: 1.2, speed: 6.0, range: 2.5 },
  Mago: { hp: 950, damage: 75, aps: 1.0, speed: 5.5, range: 8 },
  Soporte: { hp: 1050, damage: 55, aps: 1.0, speed: 5.5, range: 7 },
};

/** Máximos entre clases, para normalizar las barras de estadísticas. */
export const CLASS_MAX = { hp: 1250, damage: 85, speed: 6.0, range: 8 };

const ability = (slot, name, desc, cooldown) => ({ slot, name, desc, cooldown });

/**
 * Cada campeón: 4 habilidades en el orden de los íconos de art/renders/UI
 * [básico, H1, H2, definitiva]. `mvp` = kit con valores aprobados para el MVP.
 * Los demás son valores provisionales de la práctica local.
 */
export const CHAMPIONS = [
  {
    slug: 'zeus', name: 'Zeus', pantheon: 'greek', role: 'Mago', mvp: true, title: 'Señor del Rayo',
    look: 'Un rayo luminoso bifurcado en la mano, capa de tormenta y barba plateada.',
    abilities: [
      ability('Básico', 'Chispa divina', '75 de daño a distancia.', '1 s'),
      ability('H1', 'Cadena de relámpagos', '120 de daño. Puede saltar a un segundo enemigo cercano.', '7 s'),
      ability('H2', 'Campo eléctrico', '90 de daño en área.', '10 s'),
      ability('Definitiva', 'Furia del Olimpo', '260 de daño.', '40 s'),
    ],
  },
  {
    slug: 'poseidon', name: 'Poseidón', pantheon: 'greek', role: 'Tanque', title: 'Soberano de los Mares',
    look: 'Un tridente largo, barba azul rizada y hombreras de concha.',
    abilities: [
      ability('Básico', 'Golpe de tridente', '60 de daño cuerpo a cuerpo.', '1.1 s'),
      ability('H1', 'Barrera marina', 'Escudo de 155 PV durante 4 s.', '10 s'),
      ability('H2', 'Ola de impacto', '104 de daño y 28% menos velocidad por 2 s.', '9 s'),
      ability('Definitiva', 'Ira del océano', '214 de daño e inmoviliza 1.15 s.', '39 s'),
    ],
  },
  {
    slug: 'ares', name: 'Ares', pantheon: 'greek', role: 'Asesino', title: 'Dios de la Guerra',
    look: 'Casco de bronce con cresta bermellón y una sola espada.',
    abilities: [
      ability('Básico', 'Corte de guerra', '85 de daño cuerpo a cuerpo.', '0.8 s'),
      ability('H1', 'Embestida marcial', 'Avanza hasta 6 m y hace 112 de daño.', '8 s'),
      ability('H2', 'Golpe devastador', '158 de daño alrededor de él.', '11 s'),
      ability('Definitiva', 'Furia espartana', '247 de daño y 24% más velocidad por 4 s.', '39 s'),
    ],
  },
  {
    slug: 'athena', name: 'Atenea', pantheon: 'greek', role: 'Soporte', title: 'Diosa de la Estrategia',
    look: 'Égida redonda, casco alto y una lanza luminosa.',
    abilities: [
      ability('Básico', 'Lanza de sabiduría', '55 de daño a distancia.', '1 s'),
      ability('H1', 'Escudo de égida', 'Escudo de 150 PV por 5 s para un aliado o para ella.', '10 s'),
      ability('H2', 'Inspiración táctica', 'Cura 95 y da 19% más velocidad por 4 s a su grupo.', '12 s'),
      ability('Definitiva', 'Protección del Olimpo', 'Cura 132 y da 142 PV de escudo a su grupo.', '43 s'),
    ],
  },
  {
    slug: 'ra', name: 'Ra', pantheon: 'egyptian', role: 'Mago', mvp: true, title: 'Sol del Desierto',
    look: 'Perfil de halcón, un disco solar sobre la cabeza y collar ancho.',
    abilities: [
      ability('Básico', 'Rayo solar', '75 de daño a distancia.', '1 s'),
      ability('H1', 'Esfera solar', '150 de daño.', '8 s'),
      ability('H2', 'Destello cegador', '60 de daño y ceguera breve.', '12 s'),
      ability('Definitiva', 'Corona del Sol', '280 de daño.', '45 s'),
    ],
  },
  {
    slug: 'horus', name: 'Horus', pantheon: 'egyptian', role: 'Tanque', title: 'Halcón Real',
    look: 'Doble corona sobre una cabeza de halcón y alas de plumas anchas.',
    abilities: [
      ability('Básico', 'Golpe celestial', '60 de daño cuerpo a cuerpo.', '1.1 s'),
      ability('H1', 'Alas protectoras', 'Escudo de 132 PV y 15% menos daño recibido por 4 s.', '10 s'),
      ability('H2', 'Descenso del halcón', '116 de daño e inmoviliza 0.68 s.', '10 s'),
      ability('Definitiva', 'Guardián del cielo', '198 de daño y 146 PV de escudo a su grupo.', '42 s'),
    ],
  },
  {
    slug: 'neith', name: 'Neith', pantheon: 'egyptian', role: 'Asesino', title: 'Tejedora del Destino',
    look: 'Corona roja alta, un arco curvo y bandas diagonales en lino oscuro.',
    abilities: [
      ability('Básico', 'Flecha divina', '85 de daño con una flecha.', '0.8 s'),
      ability('H1', 'Trampa del destino', '112 de daño e inmoviliza 1.35 s. Espera hasta 6 s.', '9 s'),
      ability('H2', 'Disparo preciso', '165 de daño con un proyectil.', '10 s'),
      ability('Definitiva', 'Hilos de la fatalidad', '224 de daño e inmoviliza 1.55 s.', '41 s'),
    ],
  },
  {
    slug: 'anubis', name: 'Anubis', pantheon: 'egyptian', role: 'Soporte', title: 'Guardián del Inframundo',
    look: 'Orejas de chacal erguidas, hocico fino y una balanza.',
    abilities: [
      ability('Básico', 'Proyectil funerario', '55 de daño a distancia.', '1 s'),
      ability('H1', 'Sello del inframundo', '95 de daño e inmoviliza 0.88 s.', '8 s'),
      ability('H2', 'Drenaje espiritual', '126 de daño y se cura 85% del daño causado.', '10 s'),
      ability('Definitiva', 'Juicio de las almas', '186 de daño y cura 155 a su grupo.', '42 s'),
    ],
  },
  {
    slug: 'tsukuyomi', name: 'Tsukuyomi', pantheon: 'japanese', role: 'Mago', title: 'Señor de la Luna',
    look: 'Una media luna de plata abierta, vestido de corte oscuro y foco lunar pálido.',
    abilities: [
      ability('Básico', 'Fragmento lunar', '75 de daño a distancia.', '1 s'),
      ability('H1', 'Espejismo nocturno', '111 de daño y ciega 1.2 s.', '7 s'),
      ability('H2', 'Eclipse lunar', '132 de daño y 24% menos velocidad por 2.2 s.', '11 s'),
      ability('Definitiva', 'Noche eterna', '247 de daño y ciega 2 s.', '44 s'),
    ],
  },
  {
    slug: 'raijin', name: 'Raijin', pantheon: 'japanese', role: 'Tanque', title: 'Dios del Trueno',
    look: 'Tambores de trueno en arco sobre la cabeza, mangas con placas y un mazo.',
    abilities: [
      ability('Básico', 'Golpe atronador', '60 de daño cuerpo a cuerpo.', '1.1 s'),
      ability('H1', 'Tambor resonante', '98 de daño alrededor y 27% menos velocidad por 2 s.', '7 s'),
      ability('H2', 'Armadura eléctrica', 'Escudo de 177 PV por 5 s.', '12 s'),
      ability('Definitiva', 'Tormenta de los cielos', '222 de daño en 3 pulsos cada 0.5 s.', '42 s'),
    ],
  },
  {
    slug: 'susanoo', name: 'Susanoo', pantheon: 'japanese', role: 'Asesino', title: 'Dios de la Tormenta',
    look: 'Cabello azotado por el viento sobre una sola hoja brillante.',
    abilities: [
      ability('Básico', 'Corte del viento', '85 de daño cuerpo a cuerpo.', '0.8 s'),
      ability('H1', 'Paso de tormenta', 'Avanza hasta 6 m, 93 de daño y 21% más velocidad por 2.5 s.', '7 s'),
      ability('H2', 'Cuchillada ciclónica', '144 de daño alrededor de él.', '9 s'),
      ability('Definitiva', 'Tempestad divina', '251 de daño y 24% menos velocidad por 2.7 s.', '41 s'),
    ],
  },
  {
    slug: 'amaterasu', name: 'Amaterasu', pantheon: 'japanese', role: 'Soporte', mvp: true, title: 'Diosa del Sol',
    look: 'Túnicas de corte en capas, una tiara erguida y un espejo circular que atrapa el amanecer.',
    abilities: [
      ability('Básico', 'Luz radiante', '55 de daño a distancia.', '1 s'),
      ability('H1', 'Bendición solar', 'Cura 140 de vida.', '10 s'),
      ability('H2', 'Espejo sagrado', 'Escudo de 160 PV.', '12 s'),
      ability('Definitiva', 'Amanecer celestial', '180 de daño y 180 de curación propia.', '45 s'),
    ],
  },
  {
    slug: 'inti', name: 'Inti', pantheon: 'inca', role: 'Mago', mvp: true, title: 'Dios del Sol Imperial',
    look: 'Máscara solar, corona escalonada de rayos y manto con borde tejido.',
    abilities: [
      ability('Básico', 'Llama del Intihuatana', '75 de daño a distancia.', '1 s'),
      ability('H1', 'Explosión solar', '130 de daño.', '7 s'),
      ability('H2', 'Círculo de luz', '100 de daño acumulado en cuatro pulsos y ralentiza.', '11 s'),
      ability('Definitiva', 'Furia del Sol', '270 de daño.', '42 s'),
    ],
  },
  {
    slug: 'viracocha', name: 'Viracocha', pantheon: 'inca', role: 'Tanque', title: 'Creador de los Andes',
    look: 'Dos bastones escalonados y un peto ancho color piedra con incrustaciones de lluvia.',
    abilities: [
      ability('Básico', 'Cetro de creación', '60 de daño cuerpo a cuerpo.', '1.1 s'),
      ability('H1', 'Muro ancestral', 'Escudo de 188 PV por 5 s.', '12 s'),
      ability('H2', 'Impacto primordial', '101 de daño e inmoviliza 1 s.', '9 s'),
      ability('Definitiva', 'Génesis del mundo', '208 de daño y 112 de curación propia.', '44 s'),
    ],
  },
  {
    slug: 'supay', name: 'Supay', pantheon: 'inca', role: 'Asesino', title: 'Señor del Ukhu Pacha',
    look: 'Una máscara mineral oscura con terrazas descendentes y vetas de luz verde.',
    abilities: [
      ability('Básico', 'Garra del Ukhu Pacha', '85 de daño cuerpo a cuerpo.', '0.8 s'),
      ability('H1', 'Paso de las sombras', 'Avanza hasta 6 m y hace 104 de daño.', '7 s'),
      ability('H2', 'Marca del inframundo', '95 de daño y 15% más daño recibido por 4 s.', '10 s'),
      ability('Definitiva', 'Descenso al Ukhu Pacha', '257 de daño y se cura 36% del daño causado.', '43 s'),
    ],
  },
  {
    slug: 'pachamama', name: 'Pachamama', pantheon: 'inca', role: 'Soporte', title: 'Madre Tierra',
    look: 'Una planta que se despliega sobre la cabeza, un chal protector y una semilla luminosa.',
    abilities: [
      ability('Básico', 'Fragmento terrestre', '55 de daño a distancia.', '1 s'),
      ability('H1', 'Raíces ancestrales', '83 de daño e inmoviliza 1.22 s.', '8 s'),
      ability('H2', 'Bendición de la tierra', 'Cura 126 y 12% menos daño recibido por 4 s a su grupo.', '11 s'),
      ability('Definitiva', 'Renacer de la naturaleza', 'Cura 242 y da 85 PV de escudo a su grupo.', '46 s'),
    ],
  },
];

/** Hoja de animación a reproducir para cada habilidad (índice = posición en `abilities`). */
export const ABILITY_ANIMS = ['BasicAttack', 'H1', 'H2', 'Ultimate'];

export const MVP_ROSTER = ['zeus', 'ra', 'amaterasu', 'inti'];
export const championBySlug = (slug) => CHAMPIONS.find((c) => c.slug === slug);

/* ---------- Mapa (docs/05) ---------- */
export const ARENA = { size: 160, border: 0.0262 };

export const REGIONS = [
  {
    key: 'greek', name: 'Olimpo', side: 'Norte', pantheon: 'greek', site: 'La Acrópolis de Atenas',
    look: 'Una columnata pálida rompe la línea del cerro sobre casas blancas, olivos y laureles.',
    rule: 'Las zonas de tormenta marcadas fuera del camino quitan 2% de la vida máxima por segundo.',
    event: 'Cada 90 s cae un rayo (8% de la vida máxima) con 5 s de aviso.',
    blessing: 'Fuerza: +10% de daño',
  },
  {
    key: 'japanese', name: 'Santuarios', side: 'Este', pantheon: 'japanese', site: 'El castillo de Himeji',
    look: 'Aleros oscuros escalonados, torii que guían a la aldea de madera y cerezos junto al agua.',
    rule: 'El bambú y el pasto alto ocultan al campeón y rompen las fijaciones de objetivo.',
    event: 'Cada 90 s llega una niebla de 20 s, con 5 s de aviso.',
    blessing: 'Curación: +10% de poder de curación',
  },
  {
    key: 'inca', name: 'Imperio Inca', side: 'Sur', pantheon: 'inca', site: 'Santuario histórico de Machu Picchu',
    look: 'Terrazas cultivadas alrededor de escaleras de piedra, una aldea en la cima y la piedra del sol sobre el arroyo.',
    rule: 'Las terrazas y los caminos elevados dan más visión (19 / 24 m). Las estadísticas no cambian.',
    event: 'Cada 90 s un deslizamiento bloquea caminos por 15 s, con 5 s de aviso.',
    blessing: 'Vitalidad: +10% de vida máxima',
  },
  {
    key: 'egyptian', name: 'Desierto', side: 'Oeste', pantheon: 'egyptian', site: 'La antigua Tebas',
    look: 'Dos pilonos enormes enmarcan la entrada. Verde de río, arena al viento y pirámides al fondo.',
    rule: 'La arena fuera del camino reduce la velocidad 20%. Los juncos ocultan al campeón.',
    event: 'Cada 90 s una tormenta de arena de 20 s reduce la visibilidad, con 5 s de aviso.',
    blessing: 'Resistencia: −10% de daño recibido',
  },
];

/* ---------- Zona segura (docs/05): minuto, radio en metros, daño por segundo (% vida máx) ---------- */
export const SAFE_ZONE = [
  { minute: 5, radius: 113, damage: 1 },
  { minute: 7, radius: 73, damage: 1.5 },
  { minute: 9, radius: 53, damage: 2 },
  { minute: 11, radius: 33, damage: 3 },
  { minute: 13, radius: 16, damage: 4 },
  { minute: 15, radius: 4, damage: 6 },
];

/** Capturas del borde de la zona que existen en public/media/zone. */
export const ZONE_SHOTS = [113, 53, 33, 16, 4];

export const MATCH_ACTS = [
  { key: 'entry', minute: 0, title: 'Entrada y asignación', summary: 'Cada jugador paga 2.00 USDC desde su propia wallet. Un campeón se asigna al azar.' },
  { key: 'prep', minute: 2, title: 'Preparación · min 0–5', summary: 'Explora, equipa y toma contratos con tu panteón. Nadie puede morir. Cada región tiene su propio terreno.' },
  { key: 'combat', minute: 5, title: 'Combate · min 5–15', summary: 'Las alianzas terminan y el Eclipse cierra la zona segura. Sin reaparición.' },
  { key: 'eclipse', minute: 12, title: 'El Eclipse Final · min 12', summary: 'Aparece una reliquia dentro de la zona segura. Captúrala 20 segundos seguidos. Si te hacen daño, el progreso se reinicia.' },
  { key: 'result', minute: 15, title: 'Resultado', summary: 'Gana el último en pie. Si quedan varios, hay hasta 60 s de muerte súbita y luego desempates.' },
];

/* ---------- Economía (docs/07) ---------- */
export const TICKET = 2 * USDC;

export const POT_SPLIT = [
  { key: 'contracts', label: 'Contratos Divinos', percent: 50, color: '#EAB308', desc: 'Misiones que aparecen cada 90 s: Altar de la Fe, Reliquia Perdida, Caza de Campeón y más.' },
  { key: 'loot', label: 'Botín Divino', percent: 10, color: '#14F195', desc: '8 cofres de 0.10 USDC en el mapa. Debes llevarlos a un santuario para asegurarlos.' },
  { key: 'ascension', label: 'Ascensión Divina', percent: 30, color: '#6FA0FF', desc: 'Premios finales: 70% para el 1.º, 20% para el 2.º y 10% para el 3.º.' },
  { key: 'reserve', label: 'Reserva de operación', percent: 10, color: '#F0657C', desc: 'Mantiene la plataforma funcionando.' },
];

export const POT_MODES = [
  { key: 'mvp', label: 'MVP · 4 jugadores', players: 4 },
  { key: 'full', label: 'Juego completo · 12 jugadores', players: 12 },
];

export const PRIZE_SPLIT = [
  { place: '1.º', percent: 70 },
  { place: '2.º', percent: 20 },
  { place: '3.º', percent: 10 },
];

export const CONTRACTS = [
  { name: 'Altar de la Fe', rule: 'Mantén el altar: 0.05 USDC cada 15 s, hasta 8 veces.', reward: 0.4 },
  { name: 'Reliquia Perdida', rule: 'Recupera una reliquia y llévala a un santuario.', reward: 0.6 },
  { name: 'Alianza Divina', rule: 'Objetivo cooperativo con un reparto acordado antes.', reward: 0.8 },
  { name: 'Explorador', rule: 'Completa un objetivo de exploración.', reward: 0.2 },
  { name: 'Guardián', rule: 'Protege un objetivo designado.', reward: 0.3 },
  { name: 'Caza de Campeón', rule: 'Elimina a un enemigo designado en combate.', reward: 0.5 },
];

/* ---------- Armadura pagada (docs/decisions/paid-armor) ---------- */
export const ARMOR = {
  maxStake: 15,
  hardCap: 20,
  pieces: ['Cabeza', 'Torso', 'Piernas'],
  breakSplit: [
    { label: 'Atacantes (según daño)', percent: 70, color: '#14F195' },
    { label: 'Premios de Ascensión', percent: 20, color: '#6FA0FF' },
    { label: 'Reserva de operación', percent: 10, color: '#F0657C' },
  ],
};

/** Durabilidad = 100 + floor(200 × s ÷ (s + 6,000,000)), con `s` en unidades base. */
export const armorDurability = (stakeUnits) => 100 + Math.floor((200 * stakeUnits) / (stakeUnits + 6 * USDC));

/* ---------- MagicBlock (docs/08) ---------- */
export const FLOW_STEPS = [
  { key: 'hold', title: 'Solana guarda el pozo', desc: 'Los 4 tickets de 2.00 USDC quedan en custodia de un programa en Solana Devnet.' },
  { key: 'delegate', title: 'Se delega la partida', desc: 'El estado de la partida y el libro de recompensas pasan a un Ephemeral Rollup de MagicBlock.' },
  { key: 'record', title: 'Se registra en vivo', desc: 'Cada tick del altar y cada botín se acreditan al instante, sin gas en pleno combate.' },
  { key: 'checkpoint', title: 'Punto de control cada 30 s', desc: 'El rollup confirma su estado en Solana a intervalos regulares.' },
  { key: 'undelegate', title: 'Termina la partida', desc: 'Se confirma el estado final y se recupera el control en Solana.' },
  { key: 'settle', title: 'Un solo pago', desc: 'Una única liquidación envía el USDC neto a la wallet de cada jugador. El pozo cierra en cero.' },
];

export const PROJECT_STATUS = [
  { area: 'Diseño del juego', state: 'done', note: 'Completo y documentado en 14 secciones.' },
  { area: 'Cliente Unity: arena de práctica', state: 'done', note: 'Dos escenas probadas en Play Mode y en build para macOS.' },
  { area: 'Arte: 16 campeones', state: 'done', note: '16 prefabs, 16 retratos, 160 animaciones y 64 previews de habilidades.' },
  { area: 'Práctica local', state: 'done', note: 'Cualquier campeón contra 11 o 3 rivales de IA. Se probaron las 64 acciones.' },
  { area: 'Servidor del juego (C#)', state: 'partial', note: 'El núcleo del dinero, el ciclo de partida y la API corren de verdad, con la wallet y el libro simulados. 85 pruebas pasan, incluidas 200 partidas aleatorias que cierran en cero.' },
  { area: 'Programas Anchor (custodia y liquidación)', state: 'planned', note: 'Aún no implementados.' },
  { area: 'Integración con MagicBlock', state: 'planned', note: 'Aún no implementada.' },
  { area: 'Builds para Android / iOS', state: 'planned', note: 'Aún no implementados. Los FPS en dispositivos no se han medido.' },
];

export const TEAM = [
  { name: 'Renzo Josimar Felix Aponte', linkedin: 'https://pe.linkedin.com/in/renzo-josimar-felix-aponte-85b858352', github: 'https://github.com/RenzoFelixAponte' },
  { name: 'Christian Maxim Ricardo Frisancho Mayorga', linkedin: 'https://pe.linkedin.com/in/christian-frisancho-41198428b', github: 'https://github.com/ChristianFrisancho' },
  { name: 'Gabriel Eduardo Romero Diez', linkedin: 'https://www.linkedin.com/in/gabriel-eduardo-romero-diez', github: 'https://github.com/gabrielromerod' },
  { name: 'Juan Aquino Espinoza', linkedin: 'https://pe.linkedin.com/in/juan-aquino-espinoza-300319315', github: 'https://github.com/Lavacacharles' },
];

export const PLAYER_VOICES = [
  {
    profile: 'Jugador competitivo de MOBA',
    quote: 'Me encanta jugar por habilidad, pero si alguien paga más y me mata de un golpe, desinstalo el juego.',
    solution: 'La armadura pagada tiene rendimientos decrecientes: 5 veces la inversión da solo 1.46 veces la durabilidad.',
  },
  {
    profile: 'Usuario de Solana',
    quote: 'No confío en juegos que crean su propia moneda porque siempre se desploma o la hackean.',
    solution: 'No hay token propio. Todo se paga en USDC desde tu wallet.',
  },
  {
    profile: 'Jugador casual de PvP',
    quote: '¿Qué pasa si alguien gana rápido y se desconecta para quedarse con la plata?',
    solution: 'Abandonar pierde todo lo ganado y se reparte en partes iguales entre quienes se quedan.',
  },
];

export const FAQ = [
  {
    q: '¿Se juega con dinero real?',
    a: 'No en esta versión. La edición del hackathon usa USDC de prueba en Solana Devnet, sin valor monetario. Usar fondos reales en mainnet es una meta futura.',
  },
  {
    q: '¿Cuánto cuesta entrar a una partida?',
    a: 'Un ticket fijo de 2.00 USDC desde tu propia wallet. Opcionalmente puedes apostar de 0 a 15 USDC como armadura. Entrenar es gratis.',
  },
  {
    q: '¿Cómo se gana dinero durante la partida?',
    a: 'Con contratos (como mantener el altar 0.05 USDC cada 15 s), botín asegurado en santuarios y los premios finales. Los monstruos nunca dan USDC y el cliente nunca otorga recompensas: todo lo valida el servidor.',
  },
  {
    q: '¿Qué pasa si me eliminan?',
    a: 'Conservas lo que ya ganaste: ticks, contratos completados y botín asegurado. El botín que llevabas sin asegurar cae al mapa.',
  },
  {
    q: '¿Y si abandono la partida?',
    a: 'Pierdes todo lo acreditado y no hay reembolso del ticket. Ese dinero se reparte en partes iguales entre los demás jugadores que no abandonaron. Tienes 60 s para reconectarte si se cae tu conexión.',
  },
  {
    q: '¿Quien paga más armadura gana siempre?',
    a: 'No. La durabilidad crece cada vez menos: 3 USDC dan 166, 15 USDC dan 242 y 20 USDC (el máximo) dan 253. Antes del minuto 5 solo se desgasta la placa gratuita, y el dinero que gana quien rompe tu armadura se puede gastar en la suya, así que la habilidad compensa.',
  },
  {
    q: '¿Por qué MagicBlock?',
    a: 'Acreditar cada tick del altar en Solana costaría tiempo y gas. En un rollup efímero se registra al instante y solo al final se hace un pago.',
  },
  {
    q: '¿En qué plataformas se juega?',
    a: 'El objetivo es Android e iOS, con cámara isométrica y controles táctiles. Hoy puedes probar la arena de práctica en Unity en una computadora, con teclado y mouse.',
  },
];
