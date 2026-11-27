const candidates = [
  'https://practice.expandtesting.com/notes/api/api-docs/swagger.json',
  'https://practice.expandtesting.com/notes/api/swagger.json',
  'https://practice.expandtesting.com/notes/api/api-docs/openapi.json',
  'https://practice.expandtesting.com/notes/api/api-docs/'
];

for (const url of candidates) {
  try {
    const res = await fetch(url);
    const text = await res.text();
    let kind = 'html';
    let count = 0;
    try {
      const json = JSON.parse(text);
      kind = 'json';
      count = Object.keys(json.paths ?? {}).length;
    } catch {}
    console.log(res.status, url, kind, 'paths=' + count, 'bytes=' + text.length);
    if (kind === 'json' && count > 0) {
      const fs = await import('node:fs/promises');
      await fs.mkdir('qa-final-notes-app/api', { recursive: true });
      await fs.writeFile('qa-final-notes-app/api/openapi.json', text);
      console.log('saved -> qa-final-notes-app/api/openapi.json');
      break;
    }
  } catch (error) {
    console.log('ERR', url, error.message);
  }
}
