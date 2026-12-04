import fs from 'node:fs';
import path from 'node:path';
import crypto from 'node:crypto';

const trxPath = process.argv[2];
const outputDir = process.argv[3] ?? 'allure-results';

if (!trxPath) {
  console.error('usage: node trx-to-allure.mjs <results.trx> [output-dir]');
  process.exit(1);
}

const source = fs.readFileSync(trxPath, 'utf8');

const classNameByTestId = new Map();
const definitionPattern = /<UnitTest\b([^>]*)>([\s\S]*?)<\/UnitTest>/g;
let definitionMatch;

while ((definitionMatch = definitionPattern.exec(source)) !== null) {
  const attributes = definitionMatch[1];
  const body = definitionMatch[2];
  const idMatch = /\bid="([^"]+)"/.exec(attributes);
  const classMatch = /className="([^"]+)"/.exec(body);
  const methodMatch = /\bTestMethod\b[^>]*\bname="([^"]+)"/.exec(body);

  if (idMatch && classMatch) {
    classNameByTestId.set(idMatch[1], {
      className: classMatch[1],
      methodName: methodMatch ? methodMatch[1] : ''
    });
  }
}

const readAttribute = (attributes, name) => {
  const match = new RegExp(`\\b${name}="([^"]*)"`).exec(attributes);
  return match ? match[1] : '';
};

const statusByOutcome = {
  Passed: 'passed',
  Failed: 'failed',
  NotExecuted: 'skipped',
  Inconclusive: 'skipped',
  Timeout: 'broken',
  Aborted: 'broken',
  Error: 'broken'
};

fs.rmSync(outputDir, { recursive: true, force: true });
fs.mkdirSync(outputDir, { recursive: true });

const resultPattern = /<UnitTestResult\b([^>]*?)\/?>/g;
let resultMatch;
let count = 0;

while ((resultMatch = resultPattern.exec(source)) !== null) {
  const attributes = resultMatch[1];

  if (!attributes.includes('testName=')) {
    continue;
  }

  const testName = readAttribute(attributes, 'testName');
  const testId = readAttribute(attributes, 'testId');
  const outcome = readAttribute(attributes, 'outcome');
  const startTime = readAttribute(attributes, 'startTime');
  const endTime = readAttribute(attributes, 'endTime');
  const duration = readAttribute(attributes, 'duration');

  const definition = classNameByTestId.get(testId);
  const className = definition ? definition.className : 'ApiTests';
  const methodName = definition && definition.methodName ? definition.methodName : testName.split('.').pop();

  const start = startTime ? Date.parse(startTime) : Date.now();
  const durationMatch = /(\d+):(\d+):(\d+(?:\.\d+)?)/.exec(duration);
  const durationMs = durationMatch
    ? ((Number(durationMatch[1]) * 3600 + Number(durationMatch[2]) * 60 + Number(durationMatch[3])) * 1000)
    : 0;
  const stop = endTime ? Date.parse(endTime) : start + Math.round(durationMs);

  const status = statusByOutcome[outcome] ?? 'unknown';
  const uuid = crypto.randomUUID();

  const result = {
    uuid,
    historyId: crypto.createHash('md5').update(`${className}.${methodName}`).digest('hex'),
    name: methodName,
    fullName: `${className}.${methodName}`,
    status,
    stage: 'finished',
    start,
    stop,
    labels: [
      { name: 'framework', value: 'xUnit' },
      { name: 'language', value: 'C#' },
      { name: 'package', value: className.split('.').slice(0, -1).join('.') },
      { name: 'testClass', value: className },
      { name: 'suite', value: className.split('.').pop() }
    ],
    parameters: [],
    steps: [],
    attachments: []
  };

  fs.writeFileSync(path.join(outputDir, `${uuid}-result.json`), JSON.stringify(result, null, 2));
  count++;
}

console.log(`готово: ${count} результатов в ${outputDir}`);
