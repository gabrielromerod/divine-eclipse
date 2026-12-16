# Divine Eclipse: War of the Pantheons

## 1. Concepto

Divine Eclipse es un Battle Royale multijugador 3D para Android e iOS inspirado en cuatro mitologías: griega, egipcia, japonesa e incaica. Los campeones cooperan inicialmente por panteón y después combaten todos contra todos hasta que queda un superviviente.

La economía forma parte del gameplay: los tickets de entrada financian un pozo común que se distribuye mediante contratos, botines y premios finales durante la partida. El Gold obtenido puede utilizarse para futuras partidas, pero no comprar ventajas competitivas.

## 2. Historia

Un eclipse provoca la convergencia de cuatro reinos mitológicos. Los dioses seleccionan campeones y les conceden poderes divinos para representar a sus panteones en una arena neutral. Aunque inicialmente colaboran por su reino, solo un combatiente alcanza la victoria definitiva. Las victorias individuales contribuyen a la clasificación global de cada panteón.

## 3. Modalidad de juego

| Característica | Decisión |
|---|---|
| Género | Battle Royale con elementos RPG y MOBA |
| Estilo gráfico | 3D estilizado |
| Cámara | Isométrica |
| Plataformas | Android e iOS |
| Jugadores (juego completo) | 12: 3 por panteón |
| Personajes (juego completo) | 16: 4 por panteón |
| Asignación | Aleatoria, equilibrada por panteón y con variedad de clases, sin repetir personajes |
| Duración | 15 minutos; hasta 60 segundos adicionales en caso de desempate |
| Preparación | 5 minutos, en alianzas temporales por panteón |
| Combate | 10 minutos, todos contra todos |
| Controles | Movimiento táctil, ataque básico asistido y habilidades dirigidas manualmente |
| Reaparición | Ninguna durante el combate |
| Modos | Entrenamiento gratuito y competitivo con ticket fijo de 200 G de prueba |
| Victoria | Último superviviente |

## 4. Panteones, personajes y habilidades

Cada panteón incluye un Mage, un Tank, un Assassin y un Support. Cada dios dispone de un ataque básico, dos habilidades especiales (H1 y H2) y una definitiva (Ultimate). Las habilidades se recargan por cooldown, sin maná. La Ultimate se desbloquea mediante la progresión dentro de la partida. Los Support pueden aplicarse a sí mismos sus habilidades defensivas y curativas.

| Panteón | Personaje | Clase | Ataque básico | H1 | H2 | Ultimate |
|---|---|---|---|---|---|---|
| Griego | Zeus | Mage | Chispa divina | Cadena de relámpagos | Campo eléctrico | Furia del Olimpo |
| Griego | Poseidón | Tank | Golpe de tridente | Barrera marina | Ola de impacto | Ira del océano |
| Griego | Ares | Assassin | Corte de guerra | Embestida marcial | Golpe devastador | Furia espartana |
| Griego | Atenea | Support | Lanza de sabiduría | Escudo de égida | Inspiración táctica | Protección del Olimpo |
| Egipcio | Ra | Mage | Rayo solar | Esfera solar | Destello cegador | Corona del Sol |
| Egipcio | Horus | Tank | Golpe celestial | Alas protectoras | Descenso del halcón | Guardián del cielo |
| Egipcio | Neith | Assassin | Flecha divina | Trampa del destino | Disparo preciso | Hilos de la fatalidad |
| Egipcio | Anubis | Support | Proyectil funerario | Sello del inframundo | Drenaje espiritual | Juicio de las almas |
| Japonés | Tsukuyomi | Mage | Fragmento lunar | Espejismo nocturno | Eclipse lunar | Noche eterna |
| Japonés | Raijin | Tank | Golpe atronador | Tambor resonante | Armadura eléctrica | Tormenta de los cielos |
| Japonés | Susanoo | Assassin | Corte del viento | Paso de tormenta | Cuchillada ciclónica | Tempestad divina |
| Japonés | Amaterasu | Support | Luz radiante | Bendición solar | Espejo sagrado | Amanecer celestial |
| Incaico | Inti | Mage | Llama del Intihuatana | Explosión solar | Círculo de luz | Furia del Sol |
| Incaico | Viracocha | Tank | Cetro de creación | Muro ancestral | Impacto primordial | Génesis del mundo |
| Incaico | Supay | Assassin | Garra del Ukhu Pacha | Paso de las sombras | Marca del inframundo | Descenso al Ukhu Pacha |
| Incaico | Pachamama | Support | Fragmento terrestre | Raíces ancestrales | Bendición de la tierra | Renacer de la naturaleza |

La progresión es temporal y tiene cinco niveles. El inventario tiene tres espacios: ataque, defensa y utilidad. El poder competitivo y el equipamiento se reinician al finalizar.

### Estadísticas base por clase

| Atributo | Tank | Assassin | Mage | Support |
|---|---:|---:|---:|---:|
| Vida máxima (HP) | 1.250 | 850 | 950 | 1.050 |
| Daño básico | 60 | 85 | 75 | 55 |
| Ataques por segundo | 0,9 | 1,2 | 1,0 | 1,0 |
| Velocidad (m/s) | 5,0 | 6,0 | 5,5 | 5,5 |
| Alcance básico (m) | 2,5 | 2,5 | 8 | 7 |

### Progresión

La experiencia (XP) se obtiene de forma mixta mediante exploración, contratos, objetivos y eliminaciones. Solo cuentan acciones verificadas por el servidor.

| Nivel | XP acumulada | Desbloqueo |
|---|---:|---|
| 1 | 0 | Ataque básico y primera habilidad especial |
| 2 | 100 | Segunda habilidad especial |
| 3 | 250 | Mejora de estadísticas del 10% sobre las estadísticas base |
| 4 | 450 | Ultimate |
| 5 | 700 | Mejora adicional del 10% sobre las estadísticas base |

Las mejoras son aditivas respecto al valor base: +10% en el nivel 3 y +20% acumulado en el nivel 5. Afectan la vida máxima, el daño y la potencia de curación. La velocidad, el alcance, la velocidad de ataque y los cooldowns permanecen constantes.

| Acción verificada | XP |
|---|---:|
| Descubrir una región | 40 |
| Completar un objetivo secundario | 60 |
| Completar un contrato | 120 |
| Asegurar un botín | 30 |
| Eliminar a un enemigo | 100 |

Una misma acción u objetivo no puede otorgar XP repetidamente. Los parámetros de progreso y combate serán configurables para playtesting.

### Parámetros de habilidades del MVP

Los siguientes valores iniciales fueron aprobados para implementación y playtesting; no constituyen un balance definitivo.

| Personaje | Habilidad | Efecto | Cooldown / intervalo |
|---|---|---|---|
| Zeus | Chispa divina | 75 de daño | 1 s |
| Zeus | Cadena de relámpagos | 120 de daño | 7 s |
| Zeus | Campo eléctrico | 90 de daño | 10 s |
| Zeus | Furia del Olimpo | 260 de daño | 40 s |
| Ra | Rayo solar | 75 de daño | 1 s |
| Ra | Esfera solar | 150 de daño | 8 s |
| Ra | Destello cegador | 60 de daño y ceguera breve | 12 s |
| Ra | Corona del Sol | 280 de daño | 45 s |
| Amaterasu | Luz radiante | 55 de daño | 1 s |
| Amaterasu | Bendición solar | 140 de curación | 10 s |
| Amaterasu | Espejo sagrado | Escudo de 160 HP | 12 s |
| Amaterasu | Amanecer celestial | 180 de daño y 180 de curación propia | 45 s |
| Inti | Llama del Intihuatana | 75 de daño | 1 s |
| Inti | Explosión solar | 130 de daño | 7 s |
| Inti | Círculo de luz | 100 de daño acumulado y ralentización | 11 s |
| Inti | Furia del Sol | 270 de daño | 42 s |

### Hitboxes y alcance

| Tipo de habilidad | Parámetro inicial |
|---|---|
| Proyectil dirigido | Alcance máximo de 12 m |
| Habilidad de área normal | Radio de 3 m |
| Ultimate de área | Radio de 5 m |

Los alcances básicos por clase no cambian. Se permiten excepciones configurables por habilidad. Las hitboxes, animaciones y duraciones específicas de los efectos deben validarse durante la implementación y el playtesting.

## 5. Mapa y eclipse

| Región | Ambientación |
|---|---|
| Norte | Olimpo griego |
| Este | Santuarios japoneses |
| Sur | Imperio incaico |
| Oeste | Desierto egipcio |
| Centro | Santuario del Eclipse, zona neutral |

Cada región tiene identidad gráfica, mecánicas y condiciones ambientales propias. Los campeones aparecen alrededor de la zona central, donde encuentran recursos iniciales, y luego se dispersan. El mapa del MVP mide **120 × 120 metros**.

### Distribución de la arena

- 4 altares regionales, uno por panteón.
- 4 santuarios regionales para asegurar botín, uno por región.
- 1 santuario central del Eclipse.
- Al menos 2 accesos por región.

### Mecánicas ambientales avanzadas

| Región | Mecánica base | Evento dinámico |
|---|---|---|
| Olimpo griego | Descargas eléctricas en áreas señalizadas | Relámpagos: daño del 8% de la vida máxima por impacto |
| Santuarios japoneses | Zonas de ocultación temporal | Niebla durante 20 segundos |
| Desierto egipcio | Reducción de visibilidad | Tormenta de arena durante 20 segundos |
| Imperio incaico | Desniveles, terrazas y caminos alternativos | Derrumbes que bloquean caminos durante 15 segundos |

Los eventos ambientales regionales se activan cada 90 segundos y muestran una advertencia previa de 5 segundos. Afectan por igual a todos los personajes, sin inmunidades exclusivas por panteón, y respetan la regla de no eliminación durante la preparación. Los patrones concretos de impacto, distribución y bloqueo se validarán durante las pruebas.

Desde el minuto 5, el eclipse reduce progresivamente la zona segura. Fuera de ella se aplica daño ambiental porcentual creciente, calculado sobre la vida máxima del campeón.

| Minuto | Radio de zona segura | Daño por segundo (% de HP máximo) |
|---:|---:|---:|
| 5 | 85 m | 1% |
| 7 | 55 m | 1,5% |
| 9 | 40 m | 2% |
| 11 | 25 m | 3% |
| 13 | 12 m | 4% |
| 15 | 3 m | 6% |

El radio disminuye y el daño aumenta gradualmente entre estos hitos. Estos son los parámetros iniciales aprobados, sujetos a validación durante playtesting.

## 6. Desarrollo de una partida

1. **Ingreso y asignación:** cada participante paga el ticket en el modo competitivo. Se forma el pozo y se asignan los campeones aleatoriamente.
2. **Preparación (minutos 0–5):** exploración, recolección de recursos, equipamiento, contratos y cooperación por panteón. No se permite dañar ni robar a compañeros; no hay eliminaciones durante esta etapa.
3. **Combate (minutos 5–15):** se disuelven las alianzas obligatorias, comienza el todos contra todos, se reduce la zona segura y continúan los contratos compatibles con el estado de la partida.
4. **The Final Eclipse (minuto 12):** aparece una reliquia dentro de la zona segura, financiada por los fondos de misiones y botines disponibles no reclamados. No se pueden reasignar fondos ya comprometidos con contratos activos.
5. **Resultado:** gana el último superviviente. Si al minuto 15 quedan varios, se activa una muerte súbita adicional de hasta 60 segundos con daño ambiental creciente. Si aún quedan varios supervivientes, se ordenan por mayor porcentaje de vida restante, luego por mayor daño efectivo causado a enemigos y finalmente por número de eliminaciones. Si persiste una igualdad exacta, comparten la posición y los premios correspondientes a las posiciones empatadas. Se registran las clasificaciones y se liquida el pozo.

## 7. Economía — Divine Treasury System

### Ticket y pozo común

Cada entrada competitiva cuesta **200 Divine Gold (G) de prueba**. Los tickets financian un pozo común por partida. El Gold ya asegurado permanece en la wallet y puede utilizarse voluntariamente para futuras partidas; no puede comprar ventajas competitivas.

| Destino | Porcentaje | Juego completo (12 × 200 G) | MVP (4 × 200 G) |
|---|---:|---:|---:|
| Divine Contracts — contratos y misiones | 50% | 1.200 G | 400 G |
| Divine Loot — botines del mapa | 10% | 240 G | 80 G |
| Divine Ascension — premios finales | 30% | 720 G | 240 G |
| Reserva operativa de plataforma | 10% | 240 G | 80 G |
| **Total** | **100%** | **2.400 G** | **800 G** |

### Divine Contracts

Los contratos aparecen dinámicamente cada 90 segundos, según el tiempo disponible y el presupuesto restante.

- Vencimiento: 180 segundos desde su emisión.
- Máximo inicial: 3 contratos ordinarios activos simultáneamente por partida.
- La recompensa completa se reserva al emitir el contrato. No se emite si el presupuesto disponible es insuficiente.
- Si el contrato vence sin completarse, devuelve su reserva al presupuesto disponible. En el minuto 12 se deja de emitir contratos ordinarios; los activos conservan sus reservas hasta que se completen, venzan o termine la partida.
- Los contratos públicos son visibles para todos; los personales, solo para su destinatario.
- Los cooperativos son voluntarios. Los participantes elegibles negocian el reparto en incrementos de 10%, sumando el 100% de la recompensa. Todos deben aceptar antes de comenzar y el acuerdo queda bloqueado hasta que se resuelva el contrato.

Ejemplo: en un contrato cooperativo de 80 G, un reparto aceptado de 60/40 acredita 48 G y 32 G respectivamente, sin crear Gold adicional.

| Contrato | Condición | Recompensa de prueba |
|---|---|---:|
| Altar de Fe | Controlar un altar durante 120 segundos consecutivos; perder el control reinicia el progreso | 40 G |
| Reliquia Perdida | Recuperar una reliquia y transportarla a un santuario | 60 G |
| Alianza Divina | Completar un objetivo cooperativo con reparto previamente acordado | 80 G |
| Explorador | Completar un objetivo de exploración | 20 G |
| Custodio | Proteger un objetivo designado | 30 G |
| Cacería de Campeón | Eliminar a un campeón enemigo designado durante el combate | 50 G |

El catálogo y los importes están aprobados. Las condiciones concretas de activación, duración y verificación de los nuevos contratos se terminarán durante la implementación. La selección de contratos respeta el presupuesto de 400 G del MVP, el límite de tres contratos activos y las restricciones de fase.

Al cumplirse y verificarse el objetivo, la recompensa se acredita al balance del jugador y queda asegurada. Cada contrato solo puede pagarse una vez.

### Divine Loot

Los botines de Gold se financian desde el pozo. En el MVP se distribuyen 8 botines de 10 G, dos por cada una de las cuatro regiones, por un total de 80 G. La distribución del juego completo deberá respetar su presupuesto de 240 G. El jugador recoge el botín y lo transporta a un santuario para asegurarlo. Si muere antes, el botín pendiente cae en el mapa. El Gold de contratos completados y botines asegurados no se pierde al morir.

### Divine Ascension

El último superviviente es el campeón. Además de las recompensas ya obtenidas, los tres primeros reciben una parte del fondo de premios finales:

| Posición | Porcentaje del fondo final | Juego completo | MVP |
|---|---:|---:|---:|
| 1.º | 70% | 504 G | 168 G |
| 2.º | 20% | 144 G | 48 G |
| 3.º | 10% | 72 G | 24 G |
| **Total** | **100%** | **720 G** | **240 G** |

Cuando existe un empate definitivo, se suman los premios de las posiciones empatadas y se reparten entre los jugadores empatados sin exceder el fondo final. El Gold obtenido por contratos y botines no determina el desempate.

Hay dos clasificaciones: posición por supervivencia y Gold obtenido durante la partida. Las victorias también suman al marcador global del panteón.

### The Final Eclipse y cierre del pozo

La reliquia central del minuto 12 se financia con los fondos de contratos y botines no reclamados y disponibles, sin duplicar recompensas ni tocar el premio fijo de los finalistas. Para asegurar la recompensa, el jugador debe capturar la reliquia durante 20 segundos consecutivos. Recibir daño enemigo interrumpe y reinicia el progreso de captura. Los fondos que finalmente no se reclamen se devuelven proporcionalmente a los participantes.

Al finalizar se consolidan recompensas, reserva operativa y devoluciones. El pozo queda en cero sin crear Gold adicional.

### Precisión y redondeo del Gold

- El Gold es divisible hasta 2 decimales (1 G = 100 unidades mínimas).
- Todos los cálculos económicos se realizan con enteros en unidades mínimas, sin aritmética de punto flotante.
- Para repartos cooperativos, premios empatados y devoluciones se aplica el método del mayor resto: asignar primero las unidades enteras correspondientes a cada cuota y distribuir las unidades sobrantes en orden descendente de los restos fraccionarios.
- Si los restos son iguales, se utiliza un orden determinista estable de participantes, fijado para la partida y verificable por el programa. El criterio exacto de ordenamiento se documentará en la implementación.
- La suma de las asignaciones debe coincidir exactamente con el importe original.

### Equidad competitiva

- Todos pagan el mismo ticket en el modo competitivo y tienen iguales oportunidades de obtener poder.
- No se permite comprar vida, daño, velocidad, reapariciones ni otros beneficios competitivos con Gold persistente.
- El poder obtenido durante una partida no se transfiere a la siguiente.
- Los contratos y premios tienen presupuesto limitado y reglas verificables.
- Existe un modo gratuito de entrenamiento.
- El MVP usa exclusivamente tokens de Devnet sin valor monetario real.

## 8. Arquitectura tecnológica

| Componente | Responsabilidad |
|---|---|
| Unity (C#) | Cliente 3D, cámara, animación, interfaz táctil y renderizado |
| Servidor de juego autoritativo | Validar movimiento, combate, objetivos y posiciones; no confiar en recompensas declaradas por el cliente |
| Solana Devnet + Rust/Anchor | Token SPL de prueba, wallets, custodia del pozo, reglas y liquidación final |
| MagicBlock Ephemeral Rollups | Estados delegados, progreso de contratos, balances y recompensas durante la partida |
| Solana Unity SDK | Conexión del juego con la infraestructura de Solana |

### Sincronización multijugador

- Servidor autoritativo: 30 Hz de simulación como configuración inicial.
- Cliente Unity: objetivo de 60 FPS en dispositivos compatibles y modo de 30 FPS.
- Predicción del movimiento local e interpolación de estados remotos.
- El servidor valida posiciones, daño, combate y objetivos. El cliente no puede adjudicarse recompensas.
- MagicBlock registra eventos económicos verificables, independientemente de la frecuencia de renderizado y simulación.

### Integración aprobada: ledger delegado

1. Se cobra el ticket y se custodian los Gold de prueba en Solana Devnet.
2. Se delega el estado de la partida y el ledger de recompensas a MagicBlock.
3. Durante el juego se registra cada evento económico verificable sobre el rollup: capturas, contratos, reservas, botines asegurados y cambios de balances.
4. La recompensa queda acreditada cuando el programa valida el objetivo; la acreditación y la reducción del presupuesto disponible deben ser una operación coherente y no repetible.
5. Se realizan checkpoints del ledger cada 30 segundos como estrategia de persistencia y recuperación, mediante commits según el flujo que se valide con MagicBlock. Al finalizar se confirma el estado definitivo y se devuelve el control a Solana mediante undelegación.
6. Al finalizar se liquida el pozo en los balances/token accounts de los jugadores. Cada evento económico y cada liquidación debe tener una identidad única para prevenir duplicados durante reintentos y recuperación.

En el MVP se utiliza un ledger delegado con un pozo custodiado en Solana, no transferencias SPL independientes por cada acción de combate. El saldo mostrado durante la partida distingue las recompensas acreditadas de la liquidación definitiva. La variante Ephemeral SPL Token no forma parte del alcance aprobado.

### Protección contra manipulación y colusión

- Validación autoritativa de posiciones, daño y objetivos.
- Identificador único para cada evento económico; protección idempotente contra reintentos, repeticiones y pagos duplicados.
- Detección de comportamientos coordinados abusivos, distinguiéndolos de la cooperación permitida por las reglas del juego.
- Las reglas de detección y respuesta deben validarse con pruebas antes de habilitar sanciones automáticas.

## 9. Alcance del MVP del hackathon

- 4 jugadores simultáneos y 4 personajes: Zeus, Ra, Amaterasu e Inti; uno por panteón.
- Una arena en 3D estilizado, cámara isométrica y controles móviles.
- Una partida con preparación, combate y eclipse progresivo.
- Ataques básicos, dos habilidades especiales y Ultimate por cada personaje del MVP.
- Ticket competitivo de 200 G de prueba, pozo de 800 G y la misma distribución porcentual del juego completo.
- Contratos públicos, personales y cooperativos; priorizar una implementación funcional de captura de altar, obtención/aseguramiento de botín y liquidación.
- Mostrar los movimientos del ledger de MagicBlock y su consolidación verificable en Solana Devnet.
- Compilaciones para Android e iOS.

### Criterios de aceptación del MVP

- Completar al menos 20 partidas de prueba de principio a fin con cuatro jugadores simultáneos, sin errores críticos de liquidación.
- Validar el objetivo de 60 FPS en dispositivos compatibles y el funcionamiento del modo de 30 FPS.
- Demostrar el funcionamiento en Android e iOS mediante compilaciones y pruebas en ambos sistemas.
- Verificar reconexión dentro de los 60 segundos y abandono al expirar el plazo.
- Verificar el registro de eventos y checkpoints de MagicBlock, y la liquidación del pozo en Solana Devnet.
- Probar reintentos de eventos y liquidaciones, incluyendo cancelaciones y reembolsos: cero pagos duplicados y ninguna distribución que exceda el pozo.
- Confirmar que el pozo termina en cero tras distribuir las recompensas, las devoluciones y, cuando corresponde, la reserva operativa.

El juego completo conserva el diseño de 16 personajes y 12 participantes; el MVP de cuatro participantes no necesita selección entre varios dioses por panteón. Como hay un campeón por panteón, durante la preparación se permiten contratos cooperativos voluntarios entre panteones, sin crear alianzas permanentes.

## 10. Reconexión, fallos y liquidación segura

### Desconexiones

- El jugador tiene 60 segundos para reconectarse.
- Durante el combate, su personaje permanece en el mapa y es vulnerable; durante la preparación se conservan las reglas de no eliminación.
- Al reconectar recupera el estado autoritativo de la partida.
- Desconectarse no concede un reembolso automático ni elimina el Gold asegurado.
- Si vence la ventana de 60 segundos durante el combate, el jugador es eliminado por abandono. Si vence durante la preparación, se aplica la eliminación al comenzar el combate. En ambos casos conserva el Gold asegurado y se aplican las reglas normales de botín no asegurado.
- La recuperación del estado debe usar el estado autoritativo y los checkpoints disponibles, sin duplicar recompensas.

### Cancelaciones por error verificable del servidor

- Si la partida falla y aún no hay recompensas liquidadas, se reembolsan los tickets completos y se invalidan los créditos provisionales de esa partida cancelada.
- Si existen recompensas ya liquidadas, se conservan. Todo el saldo restante se devuelve proporcionalmente a las entradas originales de los participantes. Los créditos provisionales no liquidados de la partida cancelada se invalidan.
- No se cobra la reserva operativa cuando la cancelación es por un fallo verificable del servidor. La reserva aún custodiada forma parte del saldo a devolver.
- Fórmula: saldo a devolver = pozo inicial − recompensas ya liquidadas. Devolución individual = saldo a devolver × (ticket individual / total de entradas).
- Ejemplo MVP: si el pozo inicial es 800 G y ya se liquidaron 120 G, quedan 680 G. Cada uno de los cuatro jugadores recibe 170 G de devolución, además de las recompensas que ya hubiera cobrado.
- Cada pago o devolución debe ser idempotente. El total de recompensas liquidadas y devoluciones debe coincidir con el pozo original, aplicando el método del mayor resto definido en la sección 7 para cualquier remanente de redondeo.
- La implementación del flujo de cancelación parcial debe verificarse antes de habilitarlo.

Estas reglas se aplican al MVP con Gold sin valor monetario real en Devnet.

## 11. Pendientes técnicos y de validación

Las decisiones funcionales y los parámetros iniciales de las rondas 1 a 8 están incorporados. El diseño del MVP está definido; quedan las tareas de implementación y verificación.

### Implementación y balance

- Implementar los valores de XP y niveles aprobados, estadísticas, controles, animaciones, hitboxes y habilidades. Definir duración de efectos específicos y excepciones por habilidad. Balancear los otros 12 personajes al ampliar el roster.
- Implementar la arena, los altares, santuarios, obstáculos, eventos regionales y contracción del eclipse. Validar sus interacciones y patrones.
- Implementar los seis tipos de contratos, definir las condiciones detalladas pendientes y verificar emisión, vencimiento, reservas, repartos cooperativos, botines y captura de The Final Eclipse.
- Implementar el Gold en unidades mínimas, el método del mayor resto y un criterio estable y verificable de desempate de restos.

### Seguridad e integración

- Implementar servidor autoritativo a 30 Hz, predicción, interpolación, desconexión, abandono y recuperación tras fallos.
- Implementar y verificar el ledger delegado, los checkpoints de 30 segundos y la liquidación en Solana Devnet.
- Probar cancelaciones, reintentos, idempotencia y conservación del Gold; validar medidas contra manipulación de objetivos, pagos duplicados y colusión.
- Compilar y probar Android e iOS.

### Playtesting y lanzamiento

- Ejecutar al menos 20 partidas completas de prueba con cuatro jugadores simultáneos. Criterio de aceptación: cero errores críticos de liquidación, cero pagos duplicados y cierre correcto del pozo.
- Medir rendimiento en dispositivos compatibles, objetivo de 60 FPS y modo de 30 FPS, estabilidad de red, balance de combate, XP, objetivos y economía.
- Ajustar parámetros iniciales con evidencia de pruebas sin alterar las decisiones centrales sin consenso.
- Evaluar requisitos de distribución y regulación antes de considerar una economía con valor monetario real. El MVP utiliza exclusivamente Gold de prueba en Devnet.
