import { useQuery } from '@tanstack/react-query'
import { Bell } from 'lucide-react'
import { Link } from 'react-router-dom'
import { api } from '../lib/api'
import type { NotificationDto } from '../lib/types'
import { cx } from './ui'

export function useNotifications() {
  return useQuery({
    queryKey: ['notifications'],
    queryFn: () => api.get<NotificationDto[]>('/api/notifications/my'),
    refetchInterval: 60_000,
  })
}

export function NotificationBell({ className }: { className?: string }) {
  const { data } = useNotifications()
  const unread = (data ?? []).filter((notification) => !notification.readAt).length

  return (
    <Link
      to="/notifications"
      aria-label={unread > 0 ? `Notifications, ${unread} unread` : 'Notifications'}
      title="Notifications"
      className={cx(
        'relative grid size-9 place-items-center rounded-lg text-muted transition hover:bg-brand-soft hover:text-ink',
        className,
      )}
    >
      <Bell className="size-5" />
      {unread > 0 && (
        <span className="absolute -right-0.5 -top-0.5 grid min-w-4 place-items-center rounded-full bg-danger px-1 text-[10px] font-semibold leading-4 text-white">
          {unread > 9 ? '9+' : unread}
        </span>
      )}
    </Link>
  )
}
