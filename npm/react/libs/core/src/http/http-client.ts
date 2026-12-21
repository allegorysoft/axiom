import { HttpError } from '../error-handling/models';

export type QueryParams = Record<
  string,
  string | number | boolean | null | undefined
>;

export interface HttpRequest extends RequestInit {
  query?: QueryParams;
  signal?: AbortSignal;
}

export interface HttpContext {
  url: string;
  request: HttpRequest;
}

export type HttpNext = () => Promise<Response>;

export type HttpMiddleware = (
  context: HttpContext,
  next: HttpNext,
) => Promise<Response>;

export class HttpClient {
  protected readonly middlewares: HttpMiddleware[] = [];

  constructor(
    protected readonly fetcher: typeof fetch = (...args) => fetch(...args),
  ) {}

  use(middleware: HttpMiddleware): this {
    this.middlewares.push(middleware);
    return this;
  }

  get<T>(url: string, request?: HttpRequest): Promise<T> {
    return this.request('GET', url, undefined, request);
  }

  post<T>(url: string, body?: unknown, request?: HttpRequest): Promise<T> {
    return this.request('POST', url, body, request);
  }

  put<T>(url: string, body?: unknown, request?: HttpRequest): Promise<T> {
    return this.request('PUT', url, body, request);
  }

  patch<T>(url: string, body?: unknown, request?: HttpRequest): Promise<T> {
    return this.request('PATCH', url, body, request);
  }

  delete<T>(url: string, request?: HttpRequest): Promise<T> {
    return this.request('DELETE', url, undefined, request);
  }

  send(url: string, request: HttpRequest = {}): Promise<Response> {
    return this.dispatch({ url, request: { ...request } }, 0);
  }

  protected async request<T>(
    method: string,
    url: string,
    body?: unknown,
    request: HttpRequest = {},
  ): Promise<T> {
    const context: HttpContext = {
      url,
      request: {
        ...request,
        method,
      },
    };

    if (body !== undefined) {
      this.stringifyBody(body, context);
      context.request.headers = {
        'Content-Type': this.getContentType(body),
        ...context.request.headers,
      };
    }

    const response = await this.send(context.url, context.request);
    if (response.status === 204 || response.headers.get('content-length') === '0') {
      return undefined as T;
    }

    return response.json() as Promise<T>;
  }

  protected dispatch(context: HttpContext, index: number): Promise<Response> {
    if (index === this.middlewares.length) {
      const { query, signal, ...init } = context.request;

      const options: RequestInit = {
        ...init,
        signal: signal,
      };

      return this.fetcher(this.buildUrl(context.url, query), options).then(
        (response) => {
          if (!response.ok) {
            throw new HttpError(response);
          }

          return response;
        },
      );
    }

    return this.middlewares[index](context, () =>
      this.dispatch(context, index + 1),
    );
  }

  protected buildUrl(url: string, query?: QueryParams): string {
    if (!query) {
      return url;
    }

    const params = new URLSearchParams();

    for (const [key, value] of Object.entries(query)) {
      if (value !== null && value !== undefined) {
        params.set(key, String(value));
      }
    }

    const queryString = params.toString();

    if (!queryString) {
      return url;
    }

    return `${url}${url.includes('?') ? '&' : '?'}${queryString}`;
  }

  protected stringifyBody(body: unknown, context: HttpContext) {
    if (body instanceof URLSearchParams) {
      context.request.body = body.toString();
      return;
    }

    context.request.body = JSON.stringify(body);
  }

  protected getContentType(body: unknown) {
    if (body instanceof URLSearchParams) {
      return 'application/x-www-form-urlencoded';
    }

    return 'application/json';
  }
}
