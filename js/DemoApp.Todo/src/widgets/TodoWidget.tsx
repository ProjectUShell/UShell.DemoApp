import React, { useCallback, useMemo } from 'react'
import { IDataSource, IWidget } from 'ushell-modulebase'
import { ErrorScreen } from 'ushell-common-components'
import TodoPage, { TodoFilter } from '../pages/TodoPage'
import { createTodoService, ITodoService } from '../services/TodoService'
import '../todo.css'

/** the UnitOfWork of the use case 'todo.TodoList' (defaults in module.json) */
interface TodoUnitOfWork {
  entityName?: string
  filter?: TodoFilter
  /** command fired by the "open as table" button */
  tableCommandKey?: string
  /** WORKAROUND (see PrimaryUiTokenSourceBinder): token for the module service calls */
  tokenSourceUid?: string
}

/**
 * Module entry component (exposed as './TodoWidget'). It is the only place that knows the
 * WidgetHost: it resolves datasource and service, persists the use case state and fires commands.
 * The page itself only gets plain props.
 */
const TodoWidget: React.FC<{ inputData: IWidget }> = ({ inputData }) => {
  const host = inputData.widgetHost
  const state = inputData.state
  const unitOfWork: TodoUnitOfWork = state.unitOfWork ?? {}
  const entityName: string = unitOfWork.entityName ?? 'TodoItem'

  // CRUD: the FUSE datasource declared by the module's datastore (token handling by the shell)
  const dataSource: IDataSource | null = useMemo(() => host.tryGetDataSource(entityName), [host, entityName])

  // non-CRUD operations: the module's own UJMW service, relative to the module's base url
  const service: ITodoService | null = useMemo(() => {
    const moduleBaseUrl: string | null = host.tryGetModuleBaseUrl(state.usecaseKey)
    if (!moduleBaseUrl) return null
    const proxy: any = host.createServiceProxy(
      `${moduleBaseUrl.replace(/\/$/, '')}/api/v1/todo`,
      unitOfWork.tokenSourceUid,
    )
    return createTodoService(proxy)
  }, [host, state.usecaseKey, unitOfWork.tokenSourceUid])

  // the filter is part of the use case state: it survives reloads and workspace switches
  const setFilter = useCallback(
    (filter: TodoFilter) => {
      state.unitOfWork = { ...unitOfWork, filter }
      host.populateChangedState(state)
    },
    [host, state, unitOfWork],
  )

  const openTable = useMemo(() => {
    const commandKey: string | undefined = unitOfWork.tableCommandKey
    return commandKey ? () => host.fireEvent(commandKey, {}) : undefined
  }, [host, unitOfWork.tableCommandKey])

  if (!dataSource || !dataSource.entitySchema) {
    return <ErrorScreen messages={[`No datasource for entity '${entityName}' (datastore of the module missing?).`]} />
  }
  if (!service) {
    return <ErrorScreen messages={[`The base url of use case '${state.usecaseKey}' is unknown.`]} />
  }

  return (
    <TodoPage
      dataSource={dataSource}
      service={service}
      filter={unitOfWork.filter ?? 'open'}
      onFilterChange={setFilter}
      onOpenTable={openTable}
    />
  )
}

export default TodoWidget
