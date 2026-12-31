// Procedural generator for D71 (PRJ-2643): 13 remaining case pictures for days 6 to 10.
// Tone: paper grows more overprinted, patched, and seal-crowded as the city declines toward day 10.
const fs = require('fs');
const path = require('path');

const repo = path.resolve(__dirname, '..', '..');
const picsPath = path.join(repo, 'Assets/DepartmentOfOrder/Content/Resources/Pictures.json');
const metaPath = path.join(__dirname, 'd71-jokes.json');

const K = '0d0f12', D = '24282d', C = 'f6ecd4', A = 'd9ccae',
      R = 'c4291c', U = '9c2216', G = 'e8ac57', T = '8fd7c4',
      E = '17594d', P = 'ff9f84', M = 'b4bbb8';

const r = (x, y, w, h, c) => ({ t: 'rect', x, y, w, h, c });
const p = (pts, c) => ({ t: 'poly', p: pts, c });
const o = (x, y, rx, ry, c) => ({ t: 'oval', x, y, rx, ry, c });
const tx = (x, y, w, h, c, str, px = 11, center = true) => ({ t: 'text', x, y, w, h, c, s: str, px, center });

// No cookie-cutter stickers! Each day 6-10 picture now carries its own unique diegetic wear inside its shapes.
const wear = () => [];

const person = (cx, by, h, c, hat = 'cap', arm = 'down') => {
  const sc = h / 36;
  const out = [
    p([cx - 8*sc, by - 20*sc, cx + 8*sc, by - 20*sc, cx + 10*sc, by, cx - 10*sc, by], c),
    o(cx, by - 26*sc, 5.5*sc, 6*sc, c)
  ];
  if (hat === 'top') out.push(r(cx - 5*sc, by - 40*sc, 10*sc, 10*sc, c), r(cx - 8*sc, by - 31*sc, 16*sc, 2.5*sc, c));
  else if (hat === 'cap') out.push(p([cx - 7*sc, by - 31*sc, cx + 8*sc, by - 31*sc, cx + 6*sc, by - 35*sc, cx - 6*sc, by - 35*sc], c));
  else if (hat === 'bowler') out.push(o(cx, by - 32*sc, 6.5*sc, 4.5*sc, c), r(cx - 8.5*sc, by - 31*sc, 17*sc, 2.2*sc, c));
  if (arm === 'up') out.push(p([cx + 7*sc, by - 18*sc, cx + 14*sc, by - 29*sc, cx + 11*sc, by - 31*sc, cx + 4*sc, by - 20*sc], c));
  else if (arm === 'out') out.push(p([cx + 6*sc, by - 17*sc, cx + 16*sc, by - 15*sc, cx + 15*sc, by - 11*sc, cx + 5*sc, by - 13*sc], c));
  return out;
};

const d71 = [
  // 1. span — Day 6: half-built bridge stopping dead over canal
  {
    id: 'span', day: 6, ward: 'Ring', title: 'The unfunded bank',
    layout: 'bottom-right-tab', evidence: 'Half bridge cancelled mid-air',
    joke: 'Half a stone bridge juts out over the canal and stops dead while workers swim across.',
    width: 184, height: 102, bg: T, border: K,
    shapes: [
      r(0, 68, 184, 34, E), r(12, 78, 36, 3, T), r(118, 86, 44, 3, T),
      r(0, 36, 94, 18, D), r(0, 54, 24, 18, K), o(54, 54, 18, 14, K), o(54, 54, 12, 10, T),
      // far bank pier waiting empty
      r(156, 36, 28, 36, U),
      // swimmer in water
      o(124, 68, 6, 5, K), r(112, 68, 12, 4, K), p([128, 64, 138, 58, 140, 62, 130, 68], K),
      ...wear(184, 102, 1)
    ],
    states: [
      { option: 0, tag: 'PAPER SHARES', shapes: [
        p([104, 48, 126, 48, 115, 30], C), p([112, 48, 134, 48, 123, 36], G),
        p([128, 62, 152, 62, 140, 44], C)
      ]},
      { option: 1, tag: 'FOOTSPAN DONE', shapes: [
        r(92, 36, 68, 14, G), r(92, 44, 68, 4, K),
        ...person(118, 36, 28, K, 'cap', 'out'),
        r(130, 22, 10, 10, C)
      ]}
    ]
  },

  // 2. hammer — Day 6: unmistakable galvanized metal bucket punched leaking by ceremonial hammer
  {
    id: 'hammer', day: 6, ward: 'Ring', title: 'A tune for the books',
    layout: 'right-plate', evidence: 'Stamped leaking iron bucket',
    joke: 'An oversized ceremonial hammer stamps a royal sun-mark so hard it punches a leak right through a metal bucket.',
    width: 170, height: 114, bg: A, border: K,
    shapes: [
      // curved wire bail handle arcing over the bucket rim
      p([52, 54, 58, 28, 112, 28, 118, 54, 113, 54, 108, 33, 62, 33, 57, 54], D),
      // unmistakable flared trapezoidal metal bucket body
      p([52, 54, 118, 54, 108, 102, 62, 102], M),
      p([52, 54, 118, 54, 114, 62, 56, 62], D),
      o(85, 54, 33, 7, K), o(85, 54, 28, 4.5, T), // water surface visible inside rim!
      // giant ceremonial hammer crashing onto bucket front
      p([106, 6, 152, 24, 146, 38, 100, 20], G),
      p([118, 22, 134, 62, 124, 66, 108, 26], U),
      // sun-mark hole + arcing water jet pouring out!
      o(85, 80, 9, 9, G), o(85, 80, 4.5, 4.5, K),
      p([85, 84, 52, 100, 32, 114, 48, 114, 66, 98], T)
    ],
    states: [
      { option: 0, tag: 'SUN LEAK', shapes: [
        o(85, 80, 12, 12, R), o(85, 80, 6, 6, K),
        p([85, 82, 40, 102, 14, 114, 52, 114, 72, 98], T),
        o(48, 110, 42, 6, T)
      ]},
      { option: 1, tag: 'DOUBLE STAMP', shapes: [
        // ink smudge & double-printed slanted error marks
        p([30, 62, 82, 56, 86, 88, 34, 94], R),
        p([86, 68, 138, 62, 142, 94, 90, 100], R),
        r(38, 68, 36, 4, C), r(94, 74, 36, 4, C), r(38, 79, 26, 4, C), r(94, 85, 26, 4, C)
      ]},
      { option: 2, tag: 'PERSONAL DIE', shapes: [
        p([52, 54, 118, 54, 108, 102, 62, 102], M),
        r(64, 68, 42, 24, G), r(70, 74, 30, 12, K), r(76, 77, 18, 6, G),
        ...person(26, 108, 44, K, 'top', 'up')
      ]}
    ]
  },

  // 3. lease — Day 7: family tree sprouting out of rent book into kitchens
  {
    id: 'lease', day: 7, ward: 'Heights', title: 'A tenancy in the sky',
    layout: 'pinned-corner', evidence: 'Rent book sprouting branches',
    joke: 'An overgrown family tree sprouts out of the rent book with branches grabbing tiny steaming kitchens.',
    width: 162, height: 124, bg: C, border: U,
    shapes: [
      r(48, 84, 66, 30, R), r(54, 88, 54, 22, C),
      // tree trunk & reaching branches
      r(76, 40, 10, 48, U),
      p([76, 56, 36, 32, 40, 26, 80, 50], U),
      p([86, 52, 126, 28, 122, 22, 82, 46], U),
      o(32, 24, 18, 14, E), o(130, 22, 18, 14, E), o(81, 22, 22, 16, E),
      // tiny glowing kitchen windows grabbed by branches
      r(24, 20, 14, 12, G), r(124, 18, 14, 12, G),
      ...wear(162, 124, 1)
    ],
    states: [
      { option: 0, tag: 'NATIONAL ELM', shapes: [
        r(14, 82, 134, 6, R), r(20, 82, 4, 34, G), r(138, 82, 4, 34, G),
        r(116, 48, 18, 22, T), p([112, 48, 138, 48, 125, 36], T)
      ]},
      { option: 1, tag: 'ONION GALLERY', shapes: [
        r(18, 34, 126, 22, G), r(24, 40, 114, 10, C),
        o(81, 26, 12, 10, P), o(81, 24, 7, 5, C)
      ]},
      { option: 2, tag: 'RAISINLESS CAKE', shapes: [
        r(46, 48, 70, 34, C), r(46, 48, 70, 10, P),
        o(62, 66, 4, 4, K), o(86, 70, 4, 4, K), p([50, 44, 112, 80, 108, 84, 46, 48], R)
      ]}
    ]
  },

  // 4. awning — Day 7: one striped awning between wet market & dry ministers
  {
    id: 'awning', day: 7, ward: 'Heights', title: 'An awning in the will',
    layout: 'right-plate', evidence: 'Single striped awning',
    joke: 'One grand striped awning sits poised between a rain-soaked market stall and dry ministers indoors.',
    width: 176, height: 112, bg: D, border: G,
    shapes: [
      // rain streaks
      r(22, 14, 3, 18, T), r(46, 24, 3, 18, T), r(70, 10, 3, 18, T),
      // striped awning hovering above
      r(44, 16, 88, 18, R), r(58, 16, 14, 18, C), r(86, 16, 14, 18, C), r(114, 16, 14, 18, C),
      // wet market stall left
      r(14, 64, 58, 38, A), r(14, 56, 58, 8, E), ...person(43, 102, 28, C, 'cap', 'down'),
      // ministers box right
      r(108, 52, 56, 50, U), ...person(136, 102, 34, G, 'top', 'down'),
      ...wear(176, 112, 1)
    ],
    states: [
      { option: 0, tag: 'SUN SURCHARGE', shapes: [
        r(0, 0, 176, 54, D),
        r(8, 42, 70, 16, R), r(20, 42, 14, 16, C), r(48, 42, 14, 16, C),
        o(136, 26, 14, 14, G), r(132, 22, 8, 8, R)
      ]},
      { option: 1, tag: 'MINISTERS DRY', shapes: [
        r(0, 0, 176, 54, D),
        r(22, 22, 3, 24, T), r(44, 18, 3, 28, T), r(64, 24, 3, 24, T),
        r(102, 40, 68, 16, R), r(114, 40, 14, 16, C), r(142, 40, 14, 16, C)
      ]}
    ]
  },

  // 5. platform — Day 8: secret carpeted platform zero floating mid-air
  {
    id: 'platform', day: 8, ward: 'Canal', title: 'Platform zero',
    layout: 'left-margin', evidence: 'Unsupported carpeted slab',
    joke: 'A secret plush red-carpeted platform hovers between two bare platforms with no legs holding it up.',
    width: 146, height: 126, bg: A, border: K,
    shapes: [
      r(0, 96, 36, 30, D), r(110, 96, 36, 30, D),
      // floating secret platform zero
      r(30, 56, 86, 16, R), r(34, 52, 78, 6, G),
      // clock on it
      o(73, 28, 14, 14, C), r(71, 20, 4, 8, K), r(73, 28, 8, 3, R),
      tx(30, 74, 86, 22, K, 'ZERO', 11, true),
      ...wear(146, 126, 2)
    ],
    states: [
      { option: 0, tag: 'LODGINGS', shapes: [
        r(40, 38, 42, 16, C), r(40, 32, 14, 8, R),
        r(92, 36, 14, 18, G), o(99, 34, 8, 6, C)
      ]},
      { option: 1, tag: 'BOLTED BARE', shapes: [
        r(30, 56, 86, 16, D), // carpet stripped!
        r(44, 72, 6, 54, G), r(70, 72, 6, 54, G), r(96, 72, 6, 54, G),
        ...person(73, 56, 26, K, 'cap', 'down')
      ]}
    ]
  },

  // 6. route — Day 8: absurd circular transit map with every line hitting the Ministry
  {
    id: 'route', day: 8, ward: 'Canal', title: 'A straight circle',
    layout: 'bottom-right-tab', evidence: 'Loop map centred on Ministry',
    joke: 'Every tram line on the map loops endlessly back through the single red Ministry stamp in the middle.',
    width: 186, height: 102, bg: C, border: K,
    shapes: [
      o(93, 51, 40, 40, K), o(93, 51, 32, 32, C),
      o(93, 51, 14, 14, R), o(93, 51, 6, 6, C),
      r(14, 49, 158, 4, E), r(91, 8, 4, 86, G),
      o(20, 51, 6, 6, K), o(166, 51, 6, 6, K),
      ...wear(186, 102, 2)
    ],
    states: [
      { option: 0, tag: 'POCKET MAP', shapes: [
        r(0, 0, 186, 102, A),
        r(70, 30, 46, 42, C), o(93, 51, 10, 10, R), r(68, 28, 50, 4, K)
      ]},
      { option: 1, tag: 'MARKET STOP', shapes: [
        // tiny tram carrying a steaming soup pot looping TWICE around the Ministry hub!
        o(93, 51, 44, 44, R), o(93, 51, 38, 38, C),
        o(93, 51, 28, 28, E), o(93, 51, 22, 22, C),
        o(93, 51, 10, 10, R),
        r(118, 22, 42, 22, E), r(124, 27, 10, 8, G), r(138, 27, 10, 8, G),
        // steaming soup pot strapped onto tram roof
        r(128, 10, 22, 12, K), o(139, 10, 11, 4, G), r(132, 2, 3, 7, M), r(140, 0, 3, 8, M),
        o(124, 45, 4, 4, K), o(154, 45, 4, 4, K)
      ]},
      { option: 2, tag: 'ETERNAL LOOP', shapes: [
        o(93, 51, 44, 44, R), o(93, 51, 38, 38, C),
        o(93, 51, 14, 14, K), r(86, 46, 14, 10, G)
      ]}
    ]
  },

  // 7. coat — Day 8: dripping wet coat holding Venn's return ticket
  {
    id: 'coat', day: 8, ward: 'Canal', title: 'Unclaimed property',
    layout: 'right-plate', evidence: 'Dripping coat with ticket',
    joke: 'A heavy dripping coat hangs from a brass peg with a bright yellow return ticket poking out of the pocket.',
    width: 164, height: 118, bg: A, border: K,
    shapes: [
      r(74, 10, 16, 8, G),
      p([58, 18, 106, 18, 122, 92, 42, 92], E),
      p([58, 18, 40, 62, 50, 68, 66, 26], E), p([106, 18, 124, 62, 114, 68, 98, 26], E),
      // ticket poking out
      p([88, 46, 112, 40, 116, 56, 92, 62], G), r(94, 48, 14, 3, R),
      // drips into puddle
      o(56, 102, 4, 6, T), o(88, 104, 4, 6, T), o(108, 99, 4, 6, T),
      o(82, 112, 44, 6, T),
      ...wear(164, 118, 2)
    ],
    states: [
      { option: 0, tag: 'PEG: EXPECTED', shapes: [
        // tailored wool coat on brass peg with bright red dangling tag
        r(56, 6, 52, 14, C), r(60, 10, 44, 6, R),
        p([58, 18, 106, 18, 122, 92, 42, 92], E),
        p([72, 18, 92, 18, 82, 42], C),
        p([36, 54, 62, 46, 66, 66, 40, 74], R),
        r(46, 56, 12, 3, C), r(46, 63, 8, 3, C)
      ]},
      { option: 1, tag: 'SHORT SLEEVES', shapes: [
        r(0, 0, 164, 118, C),
        // tailored green coat with left sleeve snipped off by GIANT tailor's shears!
        r(74, 10, 16, 8, G),
        p([58, 18, 106, 18, 120, 92, 44, 92], E),
        p([58, 18, 42, 52, 52, 56, 66, 26], E),
        p([106, 18, 122, 62, 112, 66, 98, 26], E),
        p([40, 56, 48, 80, 38, 84, 30, 60], E), // snipped falling cuff!
        o(20, 46, 8, 8, G), o(20, 64, 8, 8, G),
        p([26, 48, 62, 58, 60, 64, 24, 54], M),
        p([26, 62, 62, 52, 60, 46, 24, 56], M)
      ]}
    ]
  },

  // 8. folio — Day 9: torn missing page dividing odd/even book
  {
    id: 'folio', day: 9, ward: 'Central', title: 'Numbering the void',
    layout: 'top-right-stamp', evidence: 'Missing middle signature page',
    joke: 'An open ledger book shows one glaring empty jagged gap where the governing page was torn right out.',
    width: 176, height: 112, bg: D, border: R,
    shapes: [
      r(14, 18, 70, 78, C), r(92, 18, 70, 78, C), r(82, 14, 12, 86, K),
      r(24, 30, 48, 4, K), r(24, 42, 42, 4, K), r(24, 54, 48, 4, K),
      // missing jagged void on right
      p([100, 26, 152, 26, 146, 52, 154, 86, 100, 86], R),
      ...wear(176, 112, 3)
    ],
    states: [
      { option: 0, tag: 'ODD ONLY', shapes: [
        // even right page blacked out, leaving a couple separated across the gutter!
        r(92, 18, 70, 78, K),
        r(24, 24, 48, 4, K), r(24, 32, 42, 4, K),
        ...person(48, 88, 34, E, 'cap', 'out'),
        ...person(126, 88, 34, C, 'bowler', 'out'),
        r(82, 14, 12, 86, R)
      ]},
      { option: 1, tag: 'TWO-SIDED', shapes: [
        // both pages cleanly filled and joined by a twin green binding ribbon above the couple!
        r(92, 18, 70, 78, C), r(102, 26, 48, 4, E), r(102, 34, 48, 4, E), r(102, 42, 48, 4, E),
        r(24, 52, 130, 7, T),
        ...person(64, 94, 26, K, 'cap', 'out'),
        ...person(112, 94, 26, E, 'bowler', 'out')
      ]},
      { option: 2, tag: 'APPENDIX SEAL', shapes: [
        // towering multi-tabbed appendix stacked taller than the ledger itself!
        r(96, 6, 66, 94, U), r(102, 12, 54, 82, C),
        r(162, 18, 12, 14, G), r(162, 38, 12, 14, R), r(162, 58, 12, 14, E),
        o(129, 54, 16, 16, R), o(129, 54, 10, 10, G)
      ]}
    ]
  },

  // 9. margin — Day 9: shrinking print & giant reading glasses
  {
    id: 'margin', day: 9, ward: 'Central', title: 'A narrow majority',
    layout: 'pinned-corner', evidence: 'Microscopic print + spectacles',
    joke: 'A wall of tiny unreadable print is crushed inside fat margins beside a massive pair of reading glasses.',
    width: 158, height: 120, bg: C, border: K,
    shapes: [
      r(38, 18, 82, 84, A), r(46, 26, 66, 68, C),
      // tiny micro-print lines
      r(54, 34, 48, 2, K), r(54, 40, 44, 2, K), r(54, 46, 50, 2, K), r(54, 52, 40, 2, K),
      // giant spectacles
      o(48, 82, 22, 16, K), o(48, 82, 16, 11, T),
      o(110, 82, 22, 16, K), o(110, 82, 16, 11, T),
      r(68, 78, 22, 6, K),
      ...wear(158, 120, 3)
    ],
    states: [
      { option: 0, tag: 'TINIER STILL', shapes: [
        r(10, 12, 138, 96, A), r(18, 20, 122, 80, C),
        r(70, 56, 18, 2, K), r(72, 61, 14, 2, K), r(74, 66, 10, 2, R)
      ]},
      { option: 1, tag: 'CASHBOX SEAT', shapes: [
        r(46, 58, 66, 38, E), r(52, 64, 54, 26, G), r(74, 68, 10, 6, K)
      ]}
    ]
  },

  // 10. quorum — Day 9: empty chair + cushion while annoyed crowd presses faces to barred gallery window!
  {
    id: 'quorum', day: 9, ward: 'Central', title: 'A quorum of one',
    layout: 'right-plate', evidence: 'Chair and cushion only',
    joke: 'Inside the grand chamber sit only a chair and a cushion while annoyed citizens peer through the locked barred gallery above.',
    width: 170, height: 114, bg: E, border: G,
    shapes: [
      // barred locked public gallery window along top wall with crowd peering in!
      r(14, 8, 142, 32, D),
      ...person(36, 40, 26, C, 'cap', 'down'),
      ...person(68, 40, 26, P, 'bowler', 'down'),
      ...person(102, 40, 26, C, 'cap', 'down'),
      ...person(134, 40, 26, M, 'bowler', 'down'),
      r(14, 8, 142, 4, K), r(14, 36, 142, 4, K),
      r(44, 8, 3, 32, K), r(84, 8, 3, 32, K), r(124, 8, 3, 32, K),
      r(0, 86, 170, 28, U),
      // lone chair (lower house) & lone velvet cushion (upper house)
      r(28, 50, 34, 28, G), r(24, 74, 42, 8, G), r(28, 82, 6, 14, K), r(56, 82, 6, 14, K),
      o(124, 78, 26, 12, R), o(124, 74, 18, 7, P)
    ],
    states: [
      { option: 0, tag: 'CREAK TAX', shapes: [
        p([64, 48, 96, 30, 100, 54, 68, 72], C), r(72, 46, 18, 5, R)
      ]},
      { option: 1, tag: 'TWO TRAMS', shapes: [
        r(14, 34, 62, 34, R), r(22, 42, 14, 14, G), r(42, 42, 14, 14, G),
        r(92, 34, 62, 34, R), r(100, 42, 14, 14, G), r(120, 42, 14, 14, G)
      ]},
      { option: 2, tag: 'RESERVED', shapes: [
        r(46, 48, 78, 34, R), r(52, 54, 66, 22, C), tx(52, 54, 66, 22, R, 'RSVD', 12, true)
      ]}
    ]
  },

  // 11. minute10 — Day 10 finale: spare minute in a drawer marked RAIN
  {
    id: 'minute10', day: 10, ward: 'Central', title: 'The last minute',
    layout: 'pinned-corner', evidence: 'Day 10 spare minute',
    joke: 'A single glowing spare minute hovers above an overflowing cabinet drawer marked RAIN at the end of day ten.',
    width: 162, height: 124, bg: K, border: G,
    shapes: [
      o(81, 44, 32, 32, G), o(81, 44, 24, 24, C), r(79, 28, 4, 16, R), r(81, 42, 12, 4, K),
      r(28, 80, 106, 36, U), r(36, 86, 90, 24, D), r(70, 94, 22, 6, G),
      ...wear(162, 124, 3)
    ],
    states: [
      { option: 0, tag: 'DRAWER: RAIN', shapes: [
        r(44, 86, 74, 24, C), tx(44, 86, 74, 24, R, 'RAIN', 14, true),
        r(64, 52, 3, 18, T), r(82, 58, 3, 18, T), r(98, 52, 3, 18, T)
      ]},
      { option: 1, tag: 'FINAL TRAM', shapes: [
        r(0, 76, 162, 48, D), r(24, 60, 114, 34, R),
        r(34, 68, 20, 14, G), r(62, 68, 20, 14, G), r(90, 68, 20, 14, G),
        o(42, 96, 7, 7, M), o(120, 96, 7, 7, M)
      ]}
    ]
  },

  // 12. ledger10 — Day 10 finale: three bills for one chair out of school milk
  {
    id: 'ledger10', day: 10, ward: 'Central', title: 'The expense of continuity',
    layout: 'bottom-right-tab', evidence: 'Day 10 chair vs milk',
    joke: 'Three tall bills pile onto one ceremonial chair beside a tiny shrinking glass of school milk.',
    width: 186, height: 104, bg: A, border: R,
    shapes: [
      r(14, 16, 40, 64, C), r(20, 24, 28, 4, R),
      r(36, 22, 40, 64, C), r(42, 30, 28, 4, R),
      r(58, 28, 40, 64, C), r(64, 36, 28, 4, R),
      // chair
      r(108, 34, 28, 32, G), r(104, 62, 36, 8, G), r(108, 70, 5, 22, K), r(131, 70, 5, 22, K),
      // school milk bottle
      r(154, 48, 20, 42, C), r(158, 38, 12, 10, C), r(156, 34, 16, 5, R),
      ...wear(186, 104, 3)
    ],
    states: [
      { option: 0, tag: 'NO ROPE', shapes: [
        r(104, 70, 36, 6, T), r(148, 30, 32, 62, A),
        // the milk has gone; its medal has not
        p([154, 48, 172, 48, 167, 72, 159, 72], R), o(163, 78, 12, 12, K), o(163, 78, 10, 10, G), o(163, 78, 4, 4, R)
      ]},
      { option: 1, tag: 'MILK THIMBLE', shapes: [
        r(148, 30, 32, 62, A),
        p([152, 92, 156, 68, 170, 68, 174, 92], M), r(154, 80, 18, 4, R), o(163, 68, 9, 4, K), o(163, 68, 7, 3, C)
      ]},
      { option: 2, tag: 'FURNITURE', shapes: [
        r(148, 42, 32, 48, U), tx(148, 56, 32, 20, G, 'OAK', 9, true)
      ]}
    ]
  },

  // 13. name10 — Day 10 finale: giant fountain pen poised above final order
  {
    id: 'name10', day: 10, ward: 'Central', title: 'A name for the record',
    layout: 'top-right-stamp', evidence: 'Day 10 final signature',
    joke: 'A monumental fountain pen hovers over the final cream decree waiting for one last grand name.',
    width: 174, height: 116, bg: C, border: K,
    shapes: [
      r(14, 14, 146, 88, A), r(22, 22, 130, 72, C),
      r(32, 36, 110, 6, K), r(32, 50, 92, 5, D),
      r(32, 78, 110, 3, R),
      // monumental angled fountain pen
      p([118, 16, 138, 6, 154, 24, 108, 72, 92, 66], K),
      p([92, 66, 108, 72, 82, 82], G),
      ...wear(174, 116, 3)
    ],
    states: [
      { option: 0, tag: 'DIRECTOR', shapes: [
        ...person(44, 92, 36, K, 'top', 'up'),
        ...person(82, 92, 32, R, 'cap', 'up'),
        ...person(118, 92, 32, E, 'bowler', 'up')
      ]},
      { option: 1, tag: 'THREE WARDS', shapes: [
        o(87, 56, 26, 26, G), o(87, 56, 18, 18, C), r(81, 46, 12, 20, R)
      ]},
      { option: 2, tag: 'MY OWN HAND', shapes: [
        p([26, 76, 52, 46, 74, 80, 104, 42, 142, 72, 136, 78, 104, 52, 74, 88, 52, 58, 32, 82], R),
        o(140, 82, 9, 9, U), o(140, 82, 5, 5, G),
        o(116, 90, 4, 4, R)
      ]}
    ]
  }
];

const base = JSON.parse(fs.readFileSync(picsPath, 'utf8'));
const ids = new Set(d71.map(x => x.id));
const kept = base.pictures.filter(p => !ids.has(p.id));
const stripped = d71.map(({ joke, ...rest }) => rest);
fs.writeFileSync(picsPath, JSON.stringify({ pictures: [...kept, ...stripped] }, null, 2) + '\n', 'utf8');
fs.writeFileSync(metaPath, JSON.stringify(d71.map(x => ({ id: x.id, day: x.day, title: x.title, joke: x.joke, options: x.states.map(st => st.tag) })), null, 2) + '\n', 'utf8');
console.log(`Added ${d71.length} D71 pictures -> ${picsPath} (total on branch: ${kept.length + stripped.length})`);
