import React from 'react'
import { IWidget, IWidgetHost, UsecaseState } from 'ushell-modulebase'
import InputsPage from '../pages/InputsPage'
import NavigationPage from '../pages/NavigationPage'
import OverlaysPage from '../pages/OverlaysPage'
import DataPage from '../pages/DataPage'
import ThemePage from '../pages/ThemePage'
import BindingPage from '../pages/BindingPage'
import ChartsPage from '../pages/ChartsPage'
import ReportsPage from '../pages/ReportsPage'
import BoardsPage from '../pages/BoardsPage'
import WizardPage from '../pages/WizardPage'
import DocumentsPage from '../pages/DocumentsPage'
import ImportPage from '../pages/ImportPage'
import CalendarPage from '../pages/CalendarPage'
import '../showcase.css'

export interface ShowcasePageProps {
  host?: IWidgetHost
  state?: UsecaseState
}

const pages: { [key: string]: React.FC<ShowcasePageProps> } = {
  inputs: InputsPage,
  navigation: NavigationPage,
  overlays: OverlaysPage,
  data: DataPage,
  theme: ThemePage,
  binding: BindingPage,
  charts: ChartsPage,
  reports: ReportsPage,
  boards: BoardsPage,
  wizard: WizardPage,
  documents: DocumentsPage,
  import: ImportPage,
  calendar: CalendarPage,
}

/**
 * Module entry component (exposed as './ShowcaseWidget').
 * Which page is shown comes from the UnitOfWork of the use case ('page'), declared in module.json.
 */
const ShowcaseWidget: React.FC<{ inputData: IWidget }> = ({ inputData }) => {
  const pageKey: string = inputData?.state?.unitOfWork?.page ?? 'inputs'
  const Page: React.FC<ShowcasePageProps> | undefined = pages[pageKey]
  return (
    <div className='h-full w-full overflow-auto'>
      <div className='mx-auto flex max-w-5xl flex-col gap-4 p-4'>
        {Page ? <Page host={inputData?.widgetHost} state={inputData?.state} /> : <div>Unknown showcase page '{pageKey}'.</div>}
      </div>
    </div>
  )
}

export default ShowcaseWidget
