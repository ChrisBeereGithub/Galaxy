import test from 'node:test';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const compiler = fileURLToPath(new URL('../node_modules/typescript/bin/tsc', import.meta.url));
const sharedConfig = fileURLToPath(new URL('../../shared/tsconfig.json', import.meta.url));

test('Location API TypeScript models type-check', () => {
  execFileSync(process.execPath, [compiler, '--project', sharedConfig, '--noEmit', '--strictNullChecks'], { stdio: 'pipe' });
});
