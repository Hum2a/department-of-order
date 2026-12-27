// Procedural generator for D70 (PRJ-2642): 16 remaining case pictures for days 1 to 5.
// Uses strictly flat cut-paper primitives (rect, slab, poly, oval, text) from Pictures.cs.
const fs = require('fs');
const path = require('path');

const repo = path.resolve(__dirname, '..', '..');
const picsPath = path.join(repo, 'Assets/DepartmentOfOrder/Content/Resources/Pictures.json');
const d70MetaPath = path.join(__dirname, 'd70-jokes.json');

// Compact palette aliases (all from the game's cut-paper palette)
const K = '0d0f12', D = '24282d', C = 'f6ecd4', A = 'd9ccae',
      R = 'c4291c', U = '9c2216', G = 'e8ac57', T = '8fd7c4',
      E = '17594d', P = 'ff9f84', M = 'b4bbb8';

const r = (x, y, w, h, c) => ({ t: 'rect', x, y, w, h, c });
const s = (x, y, w, h, c, lean = 5) => ({ t: 'slab', x, y, w, h, c, lean });
const p = (pts, c) => ({ t: 'poly', p: pts, c });
const o = (x, y, rx, ry, c) => ({ t: 'oval', x, y, rx, ry, c });
const tx = (x, y, w, h, c, str, px = 12, center = true) => ({ t: 'text', x, y, w, h, c, s: str, px, center });

// Expressive cut-paper person helper (never a plain circle on a block)
const person = (cx, by, h, c, hat = 'cap', arm = 'down') => {
  const sc = h / 36;
  const out = [];
  // torso coat (trapezoid)
  out.push(p([cx - 8*sc, by - 20*sc, cx + 8*sc, by - 20*sc, cx + 10*sc, by, cx - 10*sc, by], c));
  // head
  out.push(o(cx, by - 26*sc, 5.5*sc, 6*sc, c));
  // hat
  if (hat === 'top') {
    out.push(r(cx - 5*sc, by - 40*sc, 10*sc, 10*sc, c));
    out.push(r(cx - 8*sc, by - 31*sc, 16*sc, 2.5*sc, c));
  } else if (hat === 'cap') {
    out.push(p([cx - 7*sc, by - 31*sc, cx + 8*sc, by - 31*sc, cx + 6*sc, by - 35*sc, cx - 6*sc, by - 35*sc], c));
  } else if (hat === 'bowler') {
    out.push(o(cx, by - 32*sc, 6.5*sc, 4.5*sc, c));
    out.push(r(cx - 8.5*sc, by - 31*sc, 17*sc, 2.2*sc, c));
  }
  // arm pose
  if (arm === 'up') out.push(p([cx + 7*sc, by - 18*sc, cx + 14*sc, by - 29*sc, cx + 11*sc, by - 31*sc, cx + 4*sc, by - 20*sc], c));
  else if (arm === 'out') out.push(p([cx + 6*sc, by - 17*sc, cx + 16*sc, by - 15*sc, cx + 15*sc, by - 11*sc, cx + 5*sc, by - 13*sc], c));
  return out;
};

// Blocky vector glyphs for crisp cut-paper lettering without font dependency
const GMAP = {
  A: [[0,1,1,6],[4,1,1,6],[1,0,3,1],[1,3,3,1]],
  N: [[0,0,1,7],[4,0,1,7],[1,1,1,2],[2,3,1,2],[3,4,1,2]],
  O: [[0,1,1,5],[4,1,1,5],[1,0,3,1],[1,6,3,1]],
  '4': [[0,0,1,4],[4,0,1,7],[1,3,3,1]],
  '5': [[0,0,5,1],[0,1,1,2],[0,3,4,1],[4,4,1,2],[0,6,5,1]],
  '1': [[2,0,1,7],[1,1,1,1],[1,6,3,1]],
  '3': [[0,0,4,1],[4,1,1,2],[1,3,3,1],[4,4,1,2],[0,6,4,1]],
  V: [[0,0,1,5],[4,0,1,5],[1,5,1,2],[3,5,1,2],[2,6,1,1]],
  Z: [[0,0,5,1],[3,1,2,1],[2,2,2,1],[1,3,2,1],[0,4,2,2],[0,6,5,1]]
};
const word = (str, x, y, sc, c, gap = 1) => {
  const out = []; let cx = x;
  for (const ch of str) {
    if (ch === ' ') { cx += 3 * sc; continue; }
    const g = GMAP[ch];
    if (g) for (const [rx, ry, rw, rh] of g) out.push(r(cx + rx*sc, y + ry*sc, rw*sc, rh*sc, c));
    cx += (5 + gap) * sc;
  }
  return out;
};

const d70 = [
  // 1. minutes — close-up clock face with bitten noon slice
  {
    id: 'minutes', day: 1, ward: 'Central', title: 'A missing minute',
    layout: 'pinned-corner', evidence: 'Clock wedge cut out of noon',
    joke: 'A literal triangular slice of noon has been cut right out of the station clock while lunch sits waiting.',
    width: 156, height: 124, bg: C, border: K,
    shapes: [
      r(0, 0, 156, 124, C),
      o(78, 60, 50, 50, K), o(78, 60, 44, 44, C),
      r(76, 20, 4, 8, K), r(76, 92, 4, 8, K), r(38, 58, 8, 4, K), r(110, 58, 8, 4, K),
      // missing wedge slice cut out between 11 and 12
      p([78, 60, 62, 18, 78, 16], K),
      r(76, 26, 4, 34, K), r(78, 58, 22, 4, R), o(78, 60, 5, 5, R),
      // tiny lunch tin below
      r(12, 88, 36, 22, E), r(10, 86, 40, 5, G), r(24, 80, 12, 6, K)
    ],
    states: [
      { option: 0, tag: 'DOUBLE NOON', shapes: [
        o(40, 20, 12, 12, G), o(116, 20, 12, 12, G),
        p([78, 60, 62, 18, 78, 16], R),
        r(74, 24, 4, 36, R), r(80, 24, 4, 36, K),
        o(132, 92, 14, 14, G), r(126, 90, 12, 4, R)
      ]},
      { option: 1, tag: 'SHORTER DAY', shapes: [
        r(0, 0, 156, 124, A),
        o(78, 60, 52, 30, K), o(78, 60, 46, 24, C),
        r(76, 42, 4, 18, K), r(78, 58, 26, 4, R),
        p([118, 24, 146, 24, 132, 60], G), r(128, 60, 8, 26, G), r(118, 86, 28, 8, K)
      ]}
    ]
  },

  // 2. seats — overhead map of Platform Four
  {
    id: 'seats', day: 1, ward: 'Central', title: 'Seats of honour',
    layout: 'bottom-right-tab', evidence: 'Empty bench bolt marks',
    joke: 'Commuters stand clapping along Platform Four beside blank pale scars where every bench was unbolted.',
    width: 186, height: 100, bg: E, border: K,
    shapes: [
      r(0, 0, 186, 26, D), r(0, 26, 186, 5, G),
      r(0, 31, 186, 69, A),
      // blank bench bolt scars
      r(18, 52, 40, 16, C), o(22, 56, 2, 2, K), o(54, 56, 2, 2, K), o(22, 64, 2, 2, K), o(54, 64, 2, 2, K),
      r(74, 52, 40, 16, C), o(78, 56, 2, 2, K), o(110, 56, 2, 2, K),
      r(130, 52, 40, 16, C), o(134, 56, 2, 2, K), o(166, 56, 2, 2, K),
      ...person(38, 92, 24, K, 'cap', 'up'),
      ...person(94, 92, 24, K, 'bowler', 'up'),
      ...person(150, 92, 24, K, 'cap', 'up')
    ],
    states: [
      { option: 0, tag: 'HOLD THE TRAM', shapes: [
        r(0, 4, 58, 22, R), r(48, 8, 8, 12, G),
        r(88, 36, 22, 16, K), o(99, 44, 5, 5, T),
        p([99, 36, 86, 20, 112, 20], G),
        r(92, 52, 4, 26, K), r(102, 52, 4, 26, K)
      ]},
      { option: 1, tag: 'FACE THE TOWER', shapes: [
        r(0, 31, 186, 69, A),
        r(16, 46, 44, 18, G), r(16, 58, 44, 6, K),
        r(72, 46, 44, 18, G), r(72, 58, 44, 6, K),
        r(128, 46, 44, 18, G), r(128, 58, 44, 6, K),
        ...person(38, 88, 24, K, 'cap', 'down'),
        ...person(94, 88, 24, K, 'bowler', 'down'),
        ...person(150, 88, 24, K, 'cap', 'down'),
        p([170, 96, 178, 60, 184, 96], K)
      ]},
      { option: 2, tag: 'PLATFORM FIVE', shapes: [
        r(14, 34, 62, 34, R), ...word('4', 22, 40, 3, C), p([44, 48, 56, 48, 56, 43, 68, 51, 56, 59, 56, 54, 44, 54], C),
        r(110, 34, 62, 34, K), ...word('5', 132, 40, 3, G),
        ...person(93, 94, 26, K, 'bowler', 'out')
      ]}
    ]
  },

  // 3. ink — macro close-up ink bottles & barrel
  {
    id: 'ink', day: 1, ward: 'Central', title: 'The colour of approval',
    layout: 'right-plate', evidence: 'Last crimson drop',
    joke: 'The empty red ink bottle drips its very last drop beside a towering crimson barrel and a small blue provisional bottle.',
    width: 170, height: 112, bg: D, border: R,
    shapes: [
      r(0, 78, 170, 34, A),
      // overturned empty red bottle
      p([16, 44, 54, 60, 48, 72, 10, 56], R),
      r(48, 64, 10, 8, K),
      o(56, 84, 4, 7, R),
      // small blue provisional bottle
      r(72, 48, 28, 30, T), r(78, 38, 16, 10, K), r(76, 56, 20, 12, C),
      // giant crimson barrel
      r(112, 18, 48, 60, U), r(110, 28, 52, 5, K), r(110, 62, 52, 5, K),
      ...word('V', 129, 40, 2.5, G)
    ],
    states: [
      { option: 0, tag: 'BARREL UNCORKED', shapes: [
        r(0, 78, 170, 34, A),
        o(116, 94, 48, 14, R),
        r(130, 10, 14, 10, G),
        ...person(42, 92, 44, K, 'cap', 'out')
      ]},
      { option: 1, tag: 'BLUE IS BINDING', shapes: [
        r(0, 0, 170, 78, C),
        p([10, 72, 160, 72, 160, 58, 130, 42, 40, 42, 10, 58], E),
        o(85, 72, 34, 18, C),
        r(70, 14, 30, 28, T), r(76, 8, 18, 6, K),
        o(85, 28, 8, 8, G)
      ]}
    ]
  },

  // 4. ribbon — monumental depot door tied shut
  {
    id: 'ribbon', day: 1, ward: 'Works', title: 'A matter of ribbon',
    layout: 'top-right-stamp', evidence: 'Scissors trapped inside',
    joke: 'The finished tram depot stands sealed by a giant red bow while the only pair of scissors gleams inside behind the glass.',
    width: 174, height: 112, bg: C, border: K,
    shapes: [
      r(16, 14, 142, 98, E), r(42, 30, 90, 82, K),
      r(48, 36, 78, 70, D),
      // scissors visible trapped inside
      o(80, 62, 6, 6, G), o(94, 62, 6, 6, G),
      p([83, 66, 92, 86, 88, 88, 79, 68], M), p([91, 66, 82, 86, 86, 88, 95, 68], M),
      // giant red bow sealing the outside
      r(12, 68, 150, 10, R),
      p([87, 73, 52, 52, 52, 94], R), p([87, 73, 122, 52, 122, 94], R),
      o(87, 73, 9, 9, U)
    ],
    states: [
      { option: 0, tag: 'ROOF ENTRANCE', shapes: [
        p([58, 14, 82, 2, 118, 14], K),
        r(130, 14, 4, 98, G), r(148, 14, 4, 98, G),
        r(130, 30, 22, 4, G), r(130, 50, 22, 4, G), r(130, 70, 22, 4, G), r(130, 90, 22, 4, G),
        ...person(141, 46, 26, K, 'cap', 'up')
      ]},
      { option: 1, tag: 'LATE FINES DUE', shapes: [
        r(18, 52, 58, 60, C), r(24, 60, 46, 6, R), r(24, 72, 40, 5, K), r(24, 82, 46, 5, K), r(24, 92, 34, 5, R),
        ...person(132, 110, 52, K, 'top', 'out')
      ]},
      { option: 2, tag: 'BOW TICKETS', shapes: [
        r(0, 0, 174, 112, A),
        p([87, 56, 36, 28, 36, 84], R), p([87, 56, 138, 28, 138, 84], R),
        o(87, 56, 14, 14, U),
        o(136, 92, 14, 14, G), r(110, 88, 14, 8, G)
      ]}
    ]
  },

  // 5. rent — tall building cross-section
  {
    id: 'rent', day: 2, ward: 'Heights', title: 'A pleasing surplus',
    layout: 'left-margin', evidence: 'Empty thirteenth floor',
    joke: 'The empty dark 13th floor drops a giant bill onto the glowing families living beneath it.',
    width: 140, height: 132, bg: A, border: K,
    shapes: [
      r(18, 8, 104, 124, K),
      // dark empty 13th floor
      r(24, 14, 92, 38, D),
      ...word('13', 56, 20, 2.5, M, 1.5),
      // glowing occupied floors below
      r(24, 58, 92, 32, G), r(24, 96, 92, 30, G),
      ...person(44, 88, 22, K, 'cap', 'down'),
      ...person(96, 88, 22, K, 'bowler', 'down'),
      // red bill dropping down from 13 into families
      p([58, 42, 82, 42, 84, 70, 60, 70], R), r(64, 48, 14, 3, C), r(64, 55, 10, 3, C)
    ],
    states: [
      { option: 0, tag: 'WINDOW FEE', shapes: [
        r(24, 58, 92, 32, D),
        // tenant peeking through shutter slit
        r(30, 62, 52, 24, G), r(34, 62, 14, 24, U), r(68, 62, 14, 24, U),
        o(58, 72, 6, 6, K), p([50, 78, 66, 78, 68, 86, 48, 86], K),
        // brass coin slot box mounted directly on the window pane + hand dropping coin
        r(86, 62, 26, 24, R), r(92, 70, 14, 4, K), o(99, 64, 5, 5, G),
        // lower floor facing brick wall with a tiny framed picture of a brick wall
        r(24, 96, 92, 30, U), r(42, 100, 56, 22, G), r(46, 104, 48, 14, U),
        r(46, 109, 48, 2, D), r(62, 104, 2, 5, D), r(78, 111, 2, 7, D)
      ]},
      { option: 1, tag: 'DRYING LOFT', shapes: [
        r(14, 0, 112, 16, A),
        r(28, 16, 84, 4, K),
        p([34, 20, 56, 20, 60, 42, 30, 42], C),
        p([64, 20, 86, 20, 90, 42, 60, 42], M),
        p([92, 20, 110, 20, 114, 42, 88, 42], C),
        p([74, 42, 78, 56, 70, 56], R)
      ]},
      { option: 2, tag: 'UMBRELLA STAND', shapes: [
        r(24, 14, 92, 38, E),
        r(64, 30, 12, 22, G), p([60, 22, 80, 22, 70, 14], C), r(69, 22, 2, 12, K),
        ...person(44, 88, 22, K, 'cap', 'down'),
        ...person(96, 124, 22, K, 'bowler', 'down')
      ]}
    ]
  },

  // 6. draft — dynamic diagonal wind cutaway
  {
    id: 'draft', day: 2, ward: 'Heights', title: 'An expensive breeze',
    layout: 'right-plate', evidence: 'Wig blown from window',
    joke: 'An unruly breeze gusts out of the empty floor blowing official letters and a tiny wig clean across the room.',
    width: 176, height: 108, bg: T, border: K,
    shapes: [
      r(0, 0, 32, 108, U), r(10, 24, 22, 54, C),
      // wind streaks
      r(36, 30, 58, 5, C), r(42, 46, 88, 5, C), r(34, 64, 64, 5, C),
      // tumbling letters
      p([86, 18, 118, 12, 122, 34, 90, 40], C), p([86, 18, 104, 28, 118, 12], A),
      p([118, 58, 152, 52, 156, 74, 122, 80], C),
      // floating curly wig!
      o(146, 26, 14, 9, K), o(136, 30, 7, 6, K), o(156, 30, 7, 6, K),
      r(136, 88, 30, 8, G), r(128, 86, 10, 12, K)
    ],
    states: [
      { option: 0, tag: 'ROOF ON TRAM', shapes: [
        r(0, 0, 176, 108, T),
        // roaring teal wind blast from left blowing laundry straight right
        p([0, 18, 102, 28, 102, 46, 0, 56], C),
        r(8, 28, 52, 4, T), r(22, 40, 66, 4, T),
        // flapping shirts blown horizontal
        r(14, 14, 18, 12, P), r(42, 20, 18, 12, C),
        // tram carrying ripped-off red cottage roof with shocked passengers
        r(42, 68, 118, 28, E), r(52, 74, 18, 12, G), r(78, 74, 18, 12, G), r(104, 74, 18, 12, G),
        p([24, 64, 104, 34, 172, 64], R),
        r(132, 64, 3, 18, G), o(133.5, 86, 6, 6, G), // hanging shade-fee tag!
        ...person(18, 104, 30, K, 'cap', 'up'),     // citizen chasing hat!
        o(60, 96, 6, 6, K), o(142, 96, 6, 6, K)
      ]},
      { option: 1, tag: 'WIND METER', shapes: [
        r(54, 16, 68, 76, C), r(60, 22, 56, 48, T), r(66, 10, 44, 10, K),
        r(76, 76, 24, 12, R), o(88, 82, 5, 5, G),
        ...person(34, 104, 38, K, 'cap', 'out'),
        ...person(144, 104, 38, K, 'bowler', 'out')
      ]}
    ]
  },

  // 7. key — overhead wax impression macro
  {
    id: 'key', day: 2, ward: 'Heights', title: 'Key money',
    layout: 'pinned-corner', evidence: 'Wax impression of lock 13',
    joke: 'A glowing crimson wax block preserves the notched tooth of the thirteenth key beside a keyring missing slot 13.',
    width: 158, height: 118, bg: E, border: G,
    shapes: [
      // wax seal block
      p([16, 22, 88, 16, 94, 88, 22, 94], R),
      o(40, 56, 14, 14, U), r(52, 52, 30, 8, U), r(72, 60, 5, 10, U), r(64, 60, 5, 7, U),
      // keyring missing one
      o(124, 54, 24, 24, G), o(124, 54, 18, 18, E),
      r(110, 74, 6, 26, G), r(132, 74, 6, 26, G),
      r(121, 78, 6, 18, D)
    ],
    states: [
      { option: 0, tag: 'EMPTY TIN', shapes: [
        r(0, 0, 158, 118, A),
        // puzzled citizen holding giant gold commemorative key
        ...person(34, 106, 52, K, 'cap', 'up'),
        o(48, 42, 10, 10, G), o(48, 42, 5, 5, A), r(46, 52, 4, 24, G), r(50, 66, 8, 4, G), r(50, 72, 6, 4, G),
        // dotted empty outline where biscuit tin USED to sit + arrow right
        r(68, 56, 36, 26, C), r(72, 60, 28, 18, A),
        p([84, 42, 100, 42, 100, 36, 112, 46, 100, 56, 100, 50, 84, 50], R),
        // cheeky biscuit tin moved behind velvet rope on the right!
        r(114, 52, 36, 30, E), r(112, 46, 40, 8, G), o(132, 67, 7, 7, G),
        r(108, 86, 46, 4, R), r(110, 86, 4, 22, G), r(148, 86, 4, 22, G)
      ]},
      { option: 1, tag: 'CANDLE SEAL', shapes: [
        r(0, 0, 158, 118, A),
        // sad candleless birthday cake on the left
        r(14, 62, 52, 32, P), r(14, 56, 52, 9, C), r(14, 65, 52, 3, U), r(12, 92, 56, 6, K),
        r(38, 48, 4, 8, K), r(42, 38, 3, 9, M), // crisp dark smoke curl from missing candle!
        // manila dossier folder with giant red wax puddle + cake's ONLY lit candle jammed upright
        r(78, 30, 66, 70, D), r(82, 34, 58, 62, C), r(78, 24, 28, 8, G),
        o(111, 74, 18, 15, R),
        r(107, 42, 8, 30, C), p([111, 24, 117, 36, 111, 42, 105, 36], G), o(111, 37, 2.5, 4.5, R)
      ]}
    ]
  },

  // 8. dial — station clock with giant pointing finger
  {
    id: 'dial', day: 3, ward: 'Ring', title: 'The extra hand',
    layout: 'top-right-stamp', evidence: 'Finger replacing minute hand',
    joke: 'A giant cut-paper finger sticks straight up out of the station clock instead of a readable hand.',
    width: 152, height: 128, bg: D, border: G,
    shapes: [
      o(76, 68, 52, 52, G), o(76, 68, 44, 44, C),
      r(74, 28, 4, 8, K), r(74, 100, 4, 8, K), r(36, 66, 8, 4, K), r(108, 66, 8, 4, K),
      // pointing finger pointing straight up
      r(68, 22, 16, 48, R), o(76, 22, 8, 8, R),
      r(58, 46, 12, 22, R), o(64, 46, 6, 6, R),
      r(82, 50, 12, 18, R), o(76, 68, 6, 6, K)
    ],
    states: [
      { option: 0, tag: 'POINTS AT PIGEON', shapes: [
        o(76, 14, 12, 8, M), o(84, 8, 6, 6, M), p([90, 7, 96, 9, 90, 11], G), o(86, 7, 1.5, 1.5, K),
        ...person(22, 122, 34, C, 'cap', 'up'),
        ...person(130, 122, 34, C, 'bowler', 'up')
      ]},
      { option: 1, tag: 'LATE METER', shapes: [
        r(0, 106, 152, 10, G),
        p([76, 68, 144, 34, 148, 44, 80, 76], R),
        o(76, 68, 6, 6, K)
      ]},
      { option: 2, tag: 'PRIVATE MINUTE', shapes: [
        r(24, 16, 104, 104, K),
        o(76, 68, 14, 14, G), r(73, 56, 6, 12, C), r(73, 66, 10, 5, R)
      ]}
    ]
  },

  // 9. fare — one cake, two tickets jammed in it, giant ticket-punch!
  {
    id: 'fare', day: 3, ward: 'Ring', title: 'Round trip to yesterday',
    layout: 'bottom-right-tab', evidence: 'Cake punched as return ticket',
    joke: 'Two tram tickets are stabbed right into a frosted cake while a clerk lowers a heavy red ticket-punch.',
    width: 184, height: 100, bg: C, border: K,
    shapes: [
      r(0, 74, 184, 26, E), r(0, 70, 184, 5, G),
      // frosted cake centerpiece with crisp dark outline
      r(46, 34, 92, 34, K),
      r(48, 43, 88, 23, P), r(48, 36, 88, 9, C), r(44, 66, 96, 5, K),
      // two ticket stubs stuck directly into frosting like birthday candles
      p([64, 16, 84, 12, 88, 36, 68, 40], G), r(70, 22, 12, 3, K),
      p([98, 18, 118, 14, 120, 36, 100, 40], T), r(104, 24, 12, 3, K),
      // heavy red ticket-punch jaw hovering from the right!
      p([136, 22, 180, 12, 182, 24, 138, 34], R),
      p([136, 44, 180, 52, 182, 42, 138, 36], R),
      o(140, 35, 5, 5, G)
    ],
    states: [
      { option: 0, tag: 'CAKE IN VAULT', shapes: [
        r(0, 0, 184, 70, D),
        r(48, 42, 88, 28, P), r(48, 36, 88, 10, C),
        // iron vault bars locked over the exact cake
        r(42, 12, 100, 60, K), r(48, 18, 88, 48, D),
        r(48, 42, 88, 24, P), r(48, 36, 88, 10, C),
        r(60, 12, 5, 60, M), r(82, 12, 5, 60, M), r(104, 12, 5, 60, M), r(126, 12, 5, 60, M),
        // rising stack of gold interest coins on top of cake
        o(156, 58, 12, 5, G), o(156, 50, 12, 5, G), o(156, 42, 12, 5, G), o(156, 34, 12, 5, G), o(156, 26, 12, 5, C)
      ]},
      { option: 1, tag: 'PUNCHED CAKE', shapes: [
        r(0, 0, 184, 70, C),
        r(46, 34, 92, 34, K), r(48, 43, 88, 23, P), r(48, 36, 88, 9, C),
        // huge crisp punched hole straight out of the cake + frosting lid sliding off!
        p([74, 34, 104, 34, 94, 70, 84, 70], C),
        r(54, 21, 94, 13, K), p([56, 23, 144, 13, 148, 22, 58, 32], C),
        p([134, 38, 178, 28, 180, 40, 136, 48], R)
      ]}
    ]
  },

  // 10. sleep — warm alcove: sleeping worker vs top-hatted inspector with desk
  {
    id: 'sleep', day: 3, ward: 'Works', title: 'The sleeper account',
    layout: 'right-plate', evidence: 'One warm alcove in depot',
    joke: 'A night-worker sleeps curled in the sole warm alcove while a top-hatted inspector tries to wheel in a desk.',
    width: 174, height: 112, bg: K, border: G,
    shapes: [
      // dark cold depot background + glowing amber alcove on left
      r(14, 14, 86, 86, G),
      r(20, 68, 74, 18, C), r(20, 60, 18, 10, C), // bunk bed frame
      o(32, 56, 8, 8, K),                          // sleeping worker head
      r(38, 56, 52, 16, R),                        // red blanket curled over worker
      ...word('Z', 42, 26, 2.2, K),
      ...word('Z', 60, 18, 1.6, K),
      // top-hatted inspector pushing rolling desk into the same glowing alcove!
      ...person(144, 102, 54, C, 'top', 'out'),
      r(104, 58, 30, 32, E), r(102, 54, 34, 6, G),
      o(108, 94, 4, 4, M), o(130, 94, 4, 4, M)
    ],
    states: [
      { option: 0, tag: 'DREAM FORM', shapes: [
        r(0, 0, 174, 112, K),
        r(14, 14, 146, 86, G),
        r(24, 68, 112, 18, C), o(40, 56, 9, 9, K), r(48, 56, 82, 18, R),
        // giant hanging clipboard form right above sleeping worker catching Zs!
        r(88, 16, 48, 42, C), r(98, 10, 28, 10, K),
        r(96, 26, 32, 4, R), r(96, 34, 24, 4, K), r(96, 42, 30, 4, K),
        ...word('Z', 58, 28, 2.2, K),
        p([58, 58, 92, 46, 94, 50, 60, 62], K) // sleepy hand holding pen up to form!
      ]},
      { option: 1, tag: 'LAMP APPOINTMENT', shapes: [
        r(0, 0, 174, 112, D),
        // glowing brass desk lamp hogging the ENTIRE warm alcove
        o(116, 48, 38, 38, G),
        r(84, 58, 72, 34, E), r(80, 52, 80, 8, K),
        r(110, 38, 12, 14, C), p([102, 26, 130, 26, 124, 38, 108, 38], R),
        // shivering cold worker outside in the dark reaching hands toward the crack of light
        ...person(34, 104, 52, T, 'cap', 'out'),
        r(56, 62, 18, 4, C), r(56, 70, 18, 4, T)
      ]}
    ]
  },

  // 11. whistle — midnight station roofline & brass whistle
  {
    id: 'whistle', day: 3, ward: 'Ring', title: 'A note in arrears',
    layout: 'pinned-corner', evidence: '4 AM triple salute',
    joke: 'A huge brass train whistle hovers over sleeping rooftops beneath the moon, ready to fire three blasts.',
    width: 162, height: 120, bg: K, border: P,
    shapes: [
      o(26, 24, 14, 14, C), o(33, 20, 12, 12, K),
      r(58, 28, 52, 26, G), r(104, 32, 22, 14, G), o(68, 26, 10, 6, K),
      // 3 blast wedges
      p([126, 30, 152, 18, 154, 28], R),
      p([128, 39, 156, 39, 156, 47], R),
      p([126, 48, 152, 60, 154, 50], R),
      // sleeping rooftops
      r(12, 82, 44, 38, D), p([8, 82, 34, 62, 60, 82], U),
      r(62, 78, 46, 42, D), p([58, 78, 85, 58, 112, 78], U),
      r(114, 86, 40, 34, D), p([110, 86, 134, 68, 158, 86], U)
    ],
    states: [
      { option: 0, tag: 'BROKEN WINDOW', shapes: [
        r(68, 86, 34, 24, G),
        p([70, 88, 88, 88, 74, 106], K),
        p([92, 92, 100, 104, 84, 108], T),
        ...person(34, 118, 28, C, 'cap', 'up')
      ]},
      { option: 1, tag: 'SAVED FOR SNOW', shapes: [
        r(54, 58, 34, 48, C), r(58, 62, 26, 40, T), r(60, 50, 22, 8, K),
        o(71, 82, 6, 6, C)
      ]},
      { option: 2, tag: 'DESK & SALARY', shapes: [
        r(0, 0, 162, 120, A),
        r(42, 68, 78, 38, E), r(38, 64, 86, 6, K),
        r(60, 38, 42, 22, G), r(96, 42, 18, 12, G),
        o(130, 88, 14, 14, G)
      ]}
    ]
  },

  // 12. course — warm firepot soup centerpiece
  {
    id: 'course', day: 4, ward: 'Ring', title: 'Soup in perpetuity',
    layout: 'right-plate', evidence: 'Eternal civic soup pot',
    joke: 'A bubbling iron firepot feeds fragrant soup steam over orange flames while a golden ladle waits.',
    width: 164, height: 120, bg: U, border: G,
    shapes: [
      r(38, 52, 88, 44, K), o(82, 52, 44, 12, D), o(82, 52, 36, 8, G),
      p([50, 108, 64, 88, 76, 108], G), p([74, 108, 86, 84, 100, 108], R), p([94, 108, 106, 90, 118, 108], G),
      // steam curls
      r(62, 20, 6, 22, C), r(80, 12, 6, 28, C), r(98, 22, 6, 20, C),
      // ladle
      p([110, 48, 140, 20, 145, 25, 115, 53], M)
    ],
    states: [
      { option: 0, tag: 'GUARDED SMELL', shapes: [
        r(16, 74, 132, 6, R), r(16, 74, 6, 38, G), r(142, 74, 6, 38, G),
        ...person(22, 68, 36, K, 'cap', 'down'),
        ...person(142, 68, 36, K, 'cap', 'down')
      ]},
      { option: 1, tag: 'MINISTRY BOWLS', shapes: [
        r(0, 0, 164, 120, C),
        o(82, 92, 24, 10, K), r(58, 92, 48, 12, R),
        o(82, 68, 24, 10, K), r(58, 68, 48, 12, E),
        o(82, 44, 24, 10, K), r(58, 44, 48, 12, G),
        o(82, 22, 16, 6, R)
      ]}
    ]
  },

  // 13. bill — unrolling receipt & missing trolley
  {
    id: 'bill', day: 4, ward: 'Lantern', title: 'For services rendered',
    layout: 'bottom-right-tab', evidence: 'Runaway pudding trolley',
    joke: 'An absurdly long banquet receipt coils down past an empty cook’s hat while the pudding trolley wheels away.',
    width: 184, height: 102, bg: A, border: K,
    shapes: [
      r(18, 10, 56, 84, C), r(26, 18, 40, 5, R), r(26, 28, 36, 4, K), r(26, 38, 40, 4, K),
      r(26, 48, 30, 4, K), r(26, 58, 40, 4, R), r(26, 70, 38, 8, R),
      // cook's hat flat/empty
      o(102, 74, 16, 10, C), r(88, 78, 28, 10, C),
      // runaway trolley leaving right
      r(128, 46, 48, 6, G), r(128, 68, 48, 6, G),
      r(132, 46, 4, 34, K), r(170, 46, 4, 34, K),
      o(134, 86, 6, 6, K), o(170, 86, 6, 6, K)
    ],
    states: [
      { option: 0, tag: 'AUTOGRAPH PAY', shapes: [
        r(88, 24, 82, 44, C),
        p([96, 52, 114, 32, 126, 56, 142, 34, 160, 50, 156, 55, 142, 42, 126, 62, 112, 40, 99, 57], K),
        r(88, 60, 82, 4, R)
      ]},
      { option: 1, tag: 'APRON TAX', shapes: [
        r(88, 16, 24, 48, C), o(100, 42, 9, 9, R),
        r(120, 16, 24, 48, C), o(132, 42, 9, 9, R),
        r(152, 16, 24, 48, C), o(164, 42, 9, 9, R)
      ]},
      { option: 2, tag: 'PORTRAIT BUN', shapes: [
        r(86, 10, 44, 56, G), r(92, 16, 32, 44, E),
        ...person(108, 56, 28, C, 'top', 'down'),
        o(156, 76, 16, 10, G), o(156, 71, 12, 5, C), r(138, 86, 36, 4, K)
      ]}
    ]
  },

  // 14. proof — circular steel vault hiding one tiny permit
  {
    id: 'proof', day: 5, ward: 'Central', title: 'Proof of office',
    layout: 'pinned-corner', evidence: 'Original locked in vault',
    joke: 'A colossal circular bank vault locks away a single tiny paper permit while citizens wait outside to visit it.',
    width: 158, height: 120, bg: D, border: M,
    shapes: [
      o(79, 60, 52, 52, M), o(79, 60, 44, 44, K),
      // tiny permit glowing behind bars inside
      r(64, 42, 30, 38, C), r(69, 50, 20, 4, R), r(69, 58, 16, 3, K),
      r(70, 28, 4, 64, M), r(84, 28, 4, 64, M),
      o(79, 60, 10, 10, G)
    ],
    states: [
      { option: 0, tag: 'PERMIT QUEUE', shapes: [
        ...person(22, 114, 40, C, 'cap', 'out'),
        ...person(136, 114, 40, C, 'bowler', 'down'),
        r(42, 66, 12, 16, R)
      ]},
      { option: 1, tag: 'EXPIRES WITH MILK', shapes: [
        r(0, 0, 158, 120, A),
        r(34, 42, 32, 62, C), r(40, 26, 20, 16, C), r(38, 22, 24, 5, R),
        p([84, 54, 126, 50, 130, 96, 88, 100], C),
        o(107, 74, 12, 12, R), r(106, 66, 3, 10, C), r(107, 74, 8, 3, C)
      ]}
    ]
  },

  // 15. seals — half-open desk drawer
  {
    id: 'seals', day: 5, ward: 'Central', title: 'Seal with a view',
    layout: 'right-plate', evidence: 'Drawer hiding ACTING FOR seal',
    joke: 'Beneath a pile of unread red refusal slips, an old brass stamp gleams inside a half-open desk drawer.',
    width: 170, height: 112, bg: A, border: K,
    shapes: [
      r(14, 18, 142, 80, U), r(22, 26, 126, 64, D),
      // red refusal slips tossed around
      p([28, 32, 72, 26, 76, 58, 32, 64], R), ...word('NO', 36, 38, 2, C),
      p([44, 52, 86, 46, 90, 76, 48, 82], C), r(52, 58, 26, 4, R),
      // brass stamp handle & head gleaming in corner
      r(108, 34, 18, 28, G), o(117, 30, 11, 8, G), r(98, 62, 38, 14, G), r(98, 72, 38, 4, K)
    ],
    states: [
      { option: 0, tag: 'PORTRAIT PROTEST', shapes: [
        r(0, 0, 170, 112, C),
        r(18, 16, 64, 80, G), r(24, 22, 52, 68, E),
        ...person(50, 82, 46, C, 'top', 'down'),
        r(34, 58, 32, 10, R),
        ...person(126, 104, 48, K, 'cap', 'up')
      ]},
      { option: 1, tag: 'LOCKED DRAWER', shapes: [
        r(14, 24, 142, 64, U), r(20, 30, 130, 52, K),
        r(64, 48, 42, 16, G), o(85, 56, 18, 18, R), o(85, 56, 8, 8, G)
      ]}
    ]
  },

  // 16. carbon — duplicate payslips over shrinking soap
  {
    id: 'carbon', day: 5, ward: 'Central', title: 'The duplicate wage',
    layout: 'left-margin', evidence: 'Duplicate payslip vs soap bar',
    joke: 'Two overlapping golden payslips sandwiched with blue carbon paper squash a tiny dwindling bar of cleaner’s soap.',
    width: 146, height: 126, bg: C, border: K,
    shapes: [
      r(14, 16, 94, 46, G), r(22, 26, 56, 5, K), r(22, 38, 42, 5, R),
      r(28, 30, 94, 46, D), // carbon sheet
      r(40, 44, 94, 46, G), r(48, 54, 56, 5, K), r(48, 66, 42, 5, R),
      // tiny shrinking cleaner's soap bar below
      r(46, 98, 54, 18, T), r(52, 102, 42, 10, P)
    ],
    states: [
      { option: 0, tag: 'ONE ENVELOPE', shapes: [
        r(14, 18, 118, 68, G), p([14, 18, 73, 56, 132, 18], A),
        r(28, 30, 38, 22, C), r(80, 30, 38, 22, C),
        ...person(73, 122, 32, E, 'cap', 'out')
      ]},
      { option: 1, tag: 'USED SOAP', shapes: [
        r(0, 0, 146, 126, C),
        r(46, 16, 54, 52, E), r(40, 62, 66, 10, K),
        r(68, 72, 10, 18, K),
        // tiny curved sliver of soap left
        o(73, 108, 22, 6, T), o(73, 106, 14, 3, P)
      ]},
      { option: 2, tag: 'SECOND OATH', shapes: [
        r(0, 0, 146, 126, A),
        ...person(42, 104, 52, K, 'top', 'up'),
        ...person(104, 104, 52, E, 'cap', 'up'),
        r(56, 86, 34, 24, R)
      ]}
    ]
  }
];

const base = JSON.parse(fs.readFileSync(picsPath, 'utf8'));
const d70Ids = new Set(d70.map(x => x.id));
const kept = base.pictures.filter(p => !d70Ids.has(p.id));
const stripped = d70.map(({ joke, ...rest }) => rest);
fs.writeFileSync(picsPath, JSON.stringify({ pictures: [...kept, ...stripped] }, null, 2) + '\n', 'utf8');
fs.writeFileSync(d70MetaPath, JSON.stringify(d70.map(x => ({ id: x.id, title: x.title, joke: x.joke, options: x.states.map(st => st.tag) })), null, 2) + '\n', 'utf8');
console.log(`Added ${d70.length} D70 pictures -> ${picsPath} (total: ${kept.length + stripped.length})`);
