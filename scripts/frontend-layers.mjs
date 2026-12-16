// Agrega frontend/coverage/coverage-summary.json por camada (diretório de primeiro nível em src/).
import { readFileSync } from 'node:fs';
import { resolve, relative, sep } from 'node:path';

const file = resolve(process.argv[2] ?? 'frontend/coverage/coverage-summary.json');
const srcRoot = resolve(file, '..', '..', 'src');
const summary = JSON.parse(readFileSync(file, 'utf8'));
const metrics = ['lines', 'branches', 'functions'];
const layers = new Map();

const add = (name, entry) => {
  const acc = layers.get(name) ?? { files: 0, ...Object.fromEntries(metrics.map((m) => [m, { covered: 0, total: 0 }])) };
  acc.files += 1;
  for (const m of metrics) {
    acc[m].covered += entry[m].covered;
    acc[m].total += entry[m].total;
  }
  layers.set(name, acc);
};

for (const [path, entry] of Object.entries(summary)) {
  if (path === 'total') continue;
  const parts = relative(srcRoot, path).split(sep);
  add(parts.length > 1 ? parts[0] : '(raiz: App, theme)', entry);
}

const pct = ({ covered, total }) => (total === 0 ? '-' : `${((covered / total) * 100).toFixed(1).replace('.', ',')}%`);
const cell = (m) => `${pct(m)} (${m.covered}/${m.total})`;
const t = summary.total;
const totalRow = `| **Total** | ${Object.keys(summary).length - 1} | **${t.lines.pct.toFixed(1).replace('.', ',')}%** (${t.lines.covered}/${t.lines.total}) | ${t.branches.pct.toFixed(1).replace('.', ',')}% (${t.branches.covered}/${t.branches.total}) | ${t.functions.pct.toFixed(1).replace('.', ',')}% (${t.functions.covered}/${t.functions.total}) |`;

console.log('| Camada | Arquivos | Linhas | Branches | Funções |');
console.log('|---|---:|---:|---:|---:|');
for (const [name, a] of [...layers].sort(([x], [y]) => x.localeCompare(y))) {
  console.log(`| ${name} | ${a.files} | ${cell(a.lines)} | ${cell(a.branches)} | ${cell(a.functions)} |`);
}
console.log(totalRow);
