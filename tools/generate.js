'use strict';
// 서비스 목록(tools/services.json)에서 C# 클라이언트 메서드를 만든다. 사용: node tools/generate.js
const fs = require('fs');
const path = require('path');

const root = path.resolve(__dirname, '..');
const services = JSON.parse(fs.readFileSync(path.join(__dirname, 'services.json'), 'utf8'));
const dir = path.join(root, 'src/Apick.Api');
const PATH_ENDPOINTS = {
	courtAuctionJob: '/rest/court_auction_jobs/{jobId}',
	courtAuctionJobFile: '/rest/court_auction_jobs/{jobId}/file'
};
const RESERVED = new Set(['CallAsync', 'Dispose', 'Services']);

const pascal = (name) => name.charAt(0).toUpperCase() + name.slice(1) + 'Async';
const seen = new Set();
const defs = services.map((s) => {
	const csName = pascal(s.name);
	if (seen.has(s.name) || seen.has(csName) || RESERVED.has(csName)) throw new Error('이름 충돌: ' + s.name);
	seen.add(s.name);
	seen.add(csName);
	return {
		name: s.name,
		csName,
		endpoint: PATH_ENDPOINTS[s.name] || s.endpoint,
		output: s.output,
		httpMethod: s.method,
		json: s.json,
		timeoutMs: s.timeoutMs
	};
});

let t = 'using System.Collections.Generic;\n\nnamespace Apick.Api;\n\n';
t += '// 자동 생성 파일입니다. 수정하지 마세요. / Generated file; do not edit.\ninternal static class ApickServices\n{\n';
t += '    internal static readonly IReadOnlyDictionary<string, ApickServiceDef> All = new Dictionary<string, ApickServiceDef>(System.StringComparer.Ordinal)\n    {\n';
for (const d of defs) {
	t += `        ["${d.name}"] = new ApickServiceDef("${d.endpoint}", "${d.output}", "${d.httpMethod}", ${d.json}, ${d.timeoutMs}),\n`;
}
t += '    };\n}\n';
fs.writeFileSync(path.join(dir, 'ApickServices.g.cs'), t);

let c = 'using System.Collections.Generic;\nusing System.Threading;\nusing System.Threading.Tasks;\n\nnamespace Apick.Api;\n\n';
c += '// 자동 생성 파일입니다. 수정하지 마세요. / Generated file; do not edit.\npublic sealed partial class ApickClient\n{\n';
defs.forEach((d, i) => {
	const note = d.output === 'json' ? '' : ' (' + d.output + ')';
	c += `    /// <summary>${d.httpMethod} ${d.endpoint}${note}</summary>\n`;
	c += `    public Task<ApickResult> ${d.csName}(IDictionary<string, object?>? parameters = null, string? idempotencyKey = null, CancellationToken cancellationToken = default)\n`;
	c += `        => CallAsync("${d.name}", parameters, idempotencyKey, cancellationToken);\n`;
	if (i < defs.length - 1) c += '\n';
});
c += '}\n';
fs.writeFileSync(path.join(dir, 'ApickClient.g.cs'), c);
console.log('generated', defs.length, 'services');
