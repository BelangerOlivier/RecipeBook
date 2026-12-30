import { render, screen } from '@testing-library/react'
import userEvent from '@testing-library/user-event'
import { expect, test } from 'vitest'
import { AccountMenu } from '@/app/AccountMenu'

async function openMenu() {
  const user = userEvent.setup()
  render(
    <>
      <AccountMenu userName="Guest" />
      <button type="button">Outside</button>
    </>,
  )
  const toggle = screen.getByRole('button', { name: 'Account: Guest' })
  await user.click(toggle)

  return { user, toggle }
}

function queryOption(name: string) {
  return screen.queryByRole('button', { name })
}

test('is closed by default', () => {
  render(<AccountMenu userName="Guest" />)

  expect(
    screen.getByRole('button', { name: 'Account: Guest' }),
  ).toHaveAttribute('aria-expanded', 'false')
  expect(queryOption('Settings')).not.toBeInTheDocument()
  expect(queryOption('Logout')).not.toBeInTheDocument()
})

test('opens on click and closes on a second click', async () => {
  const { user, toggle } = await openMenu()

  expect(toggle).toHaveAttribute('aria-expanded', 'true')
  expect(queryOption('Settings')).toBeInTheDocument()
  expect(queryOption('Logout')).toBeInTheDocument()

  await user.click(toggle)

  expect(queryOption('Settings')).not.toBeInTheDocument()
})

test.each(['Settings', 'Logout'])('closes when %s is chosen', async (name) => {
  const { user, toggle } = await openMenu()

  await user.click(screen.getByRole('button', { name }))

  expect(queryOption(name)).not.toBeInTheDocument()
  expect(toggle).toHaveFocus()
})

test('closes on Escape and returns focus to the toggle', async () => {
  const { user, toggle } = await openMenu()
  await user.tab()

  await user.keyboard('{Escape}')

  expect(queryOption('Settings')).not.toBeInTheDocument()
  expect(toggle).toHaveFocus()
})

test('closes on a click outside', async () => {
  const { user } = await openMenu()

  await user.click(document.body)

  expect(queryOption('Settings')).not.toBeInTheDocument()
})

test('closes when focus leaves the menu', async () => {
  const { user } = await openMenu()

  await user.tab()
  await user.tab()
  expect(queryOption('Settings')).toBeInTheDocument()

  await user.tab()

  expect(screen.getByRole('button', { name: 'Outside' })).toHaveFocus()
  expect(queryOption('Settings')).not.toBeInTheDocument()
})
