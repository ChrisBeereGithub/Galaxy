import test from 'node:test';
import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';

const compiler = fileURLToPath(new URL('../node_modules/typescript/bin/tsc', import.meta.url));
const sharedConfig = fileURLToPath(new URL('../../shared/tsconfig.json', import.meta.url));
const bffConfig = fileURLToPath(new URL('../tsconfig.json', import.meta.url));

test('shared and BFF configurations resolve apps-root aliases', () => {
  for (const config of [sharedConfig, bffConfig]) {
    execFileSync(process.execPath, [compiler, '--project', config, '--noEmit'], { stdio: 'pipe' });
  }
});
