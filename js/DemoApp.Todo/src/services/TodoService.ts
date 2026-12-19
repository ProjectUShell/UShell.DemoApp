/**
 * Typed client of the module service 'ITodoService' (UJMW endpoint 'todo/api/v1/todo/{Method}').
 * UJMW answers every call with { return, fault } - a fault is turned into an exception here,
 * so that the page has one visible error path.
 */
export interface TodoSummary {
  total: number
  open: number
  done: number
  overdue: number
}

export interface ITodoService {
  getSummary(): Promise<TodoSummary>
  completeAll(): Promise<number>
  deleteCompleted(): Promise<number>
}

/** what 'widgetHost.createServiceProxy' returns: every method resolves to the raw UJMW answer */
type UjmwProxy = { [method: string]: (args?: object) => Promise<{ return: any; fault: string | null }> }

export function createTodoService(proxy: UjmwProxy): ITodoService {
  async function call<T>(method: string): Promise<T> {
    const answer = await proxy[method]({})
    if (!answer || answer.fault) {
      throw new Error(answer?.fault || `'${method}' failed`)
    }
    return answer.return as T
  }
  return {
    getSummary: () => call<TodoSummary>('getSummary'),
    completeAll: () => call<number>('completeAll'),
    deleteCompleted: () => call<number>('deleteCompleted'),
  }
}
