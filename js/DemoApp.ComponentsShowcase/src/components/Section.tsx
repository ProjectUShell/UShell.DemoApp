import React from 'react'

/**
 * One showcase entry: what the component is for, how it is imported, and live examples.
 */
const Section: React.FC<{
  title: string
  components: string[]
  description?: string
  children: React.ReactNode
}> = ({ title, components, description, children }) => {
  return (
    <section className='flex flex-col gap-3 rounded-md border border-gray-300 p-4 dark:border-gray-600'>
      <header className='flex flex-col gap-1'>
        <h2 className='m-0 text-base font-semibold'>{title}</h2>
        {description && <p className='m-0 text-sm opacity-80'>{description}</p>}
        <code className='text-xs opacity-70'>
          {`import { ${components.join(', ')} } from 'ushell-common-components'`}
        </code>
      </header>
      <div className='flex flex-col gap-3'>{children}</div>
    </section>
  )
}

export default Section

/** a labeled row of examples */
export const Example: React.FC<{ label: string; children: React.ReactNode }> = ({
  label,
  children,
}) => (
  <div className='flex flex-col gap-1'>
    <span className='text-xs uppercase tracking-wide opacity-60'>{label}</span>
    <div>{children}</div>
  </div>
)

/** shows the current value of an example (to see that change events arrive) */
export const ValueView: React.FC<{ value: any }> = ({ value }) => (
  <pre className='m-0 max-h-24 overflow-auto rounded bg-black/5 p-2 text-xs dark:bg-white/10'>
    {JSON.stringify(value, null, 2)}
  </pre>
)

export const DemoButton: React.FC<{ onClick: () => void; children: React.ReactNode }> = ({
  onClick,
  children,
}) => (
  <button
    className='rounded border border-gray-400 px-3 py-1 text-sm hover:bg-black/5 dark:border-gray-500 dark:hover:bg-white/10'
    onClick={onClick}
  >
    {children}
  </button>
)
