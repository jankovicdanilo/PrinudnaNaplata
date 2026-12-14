// Routes a mocked fetch to canned envelope responses by matching the URL.
// `routes` is an array of { test: (url) => boolean, data?, status?, ok? }.
export function envelope(data) {
  return new Response(JSON.stringify({ data, success: true }), { status: 200 });
}

export function errorResponse(status, message = 'Greska', errorCode, errors) {
  return new Response(JSON.stringify({ message, success: false, errorCode, errors }), { status });
}

export function mockFetchRoutes(routes) {
  return vi.fn((url) => {
    const match = routes.find((r) => r.test(String(url)));
    if (!match) return Promise.resolve(errorResponse(404, 'No mock route'));
    return Promise.resolve(match.response);
  });
}
