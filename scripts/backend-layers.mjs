// Agrega coverage-report/backend/Cobertura.xml (união dos três projetos de teste) por camada (assembly).
import { readFileSync } from 'node:fs';

const xml = readFileSync(process.argv[2] ?? 'coverage-report/backend/Cobertura.xml', 'utf8');
const layers = [];

for (const pkg of xml.matchAll(/<package name="([^"]+)"[^>]*>([\s\S]*?)<\/package>/g)) {
  const files = new Set();
  const lines = new Map(); // "arquivo:linha" -> { hit, covBranches, totBranches }
  for (const cls of pkg[2].matchAll(/<class [^>]*filename="([^"]+)"[^>]*>([\s\S]*?)<\/class>/g)) {
    files.add(cls[1]);
    for (const l of cls[2].matchAll(/<line number="(\d+)" hits="(\d+)"([^>]*)\/>/g)) {
      const key = `${cls[1]}:${l[1]}`;
      const cond = /condition-coverage="[^"]*\((\d+)\/(\d+)\)"/.exec(l[3]);
      const prev = lines.get(key) ?? { hit: false, cb: 0, tb: 0 };
      lines.set(key, {
        hit: prev.hit || Number(l[2]) > 0,
        cb: Math.max(prev.cb, cond ? Number(cond[1]) : 0),
        tb: Math.max(prev.tb, cond ? Number(cond[2]) : 0),
      });
    }
  }
  const v = [...lines.values()];
  layers.push({
    name: pkg[1].replace('CardGenerator.', ''),
    files: files.size,
    lc: v.filter((x) => x.hit).length,
    lt: v.length,
    bc: v.reduce((s, x) => s + x.cb, 0),
    bt: v.reduce((s, x) => s + x.tb, 0),
  });
}

const pct = (c, t) => (t === 0 ? '-' : `${((c / t) * 100).toFixed(1).replace('.', ',')}%`);
const sum = (k) => layers.reduce((s, l) => s + l[k], 0);

console.log('| Camada | Arquivos | Linhas | Branches |');
console.log('|---|---:|---:|---:|');
for (const l of layers) {
  console.log(`| ${l.name} | ${l.files} | ${pct(l.lc, l.lt)} (${l.lc}/${l.lt}) | ${pct(l.bc, l.bt)} (${l.bc}/${l.bt}) |`);
}
console.log(`| **Total** | ${sum('files')} | **${pct(sum('lc'), sum('lt'))}** (${sum('lc')}/${sum('lt')}) | ${pct(sum('bc'), sum('bt'))} (${sum('bc')}/${sum('bt')}) |`);
