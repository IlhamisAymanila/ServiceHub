const Table = ({ 
  columns, 
  data, 
  keyField = 'id',
  onRowClick,
  emptyMessage = 'No data available',
  className = '',
  renderRowActions,
  striped = true,
  hoverable = true
}) => {
  if (!data || data.length === 0) {
    return (
      <div className="table-container">
        <table className="table">
          <thead>
            <tr>
              {columns.map((column) => (
                <th key={column.key} className={column.className}>
                  {column.header}
                </th>
              ))}
              {renderRowActions && <th className="w-24">Actions</th>}
            </tr>
          </thead>
          <tbody>
            <tr>
              <td colSpan={columns.length + (renderRowActions ? 1 : 0)} className="px-6 py-12 text-center text-gray-500">
                {emptyMessage}
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    );
  }

  return (
    <div className={`table-container ${className}`}>
      <table className="table">
        <thead>
          <tr>
            {columns.map((column) => (
              <th key={column.key} className={column.className}>
                {column.header}
              </th>
            ))}
            {renderRowActions && <th className="w-24">Actions</th>}
          </tr>
        </thead>
        <tbody className="divide-y divide-gray-200 bg-white">
          {data.map((row, rowIndex) => (
            <tr
              key={row[keyField] || rowIndex}
              className={`${striped && rowIndex % 2 === 1 ? 'bg-gray-50' : ''} ${hoverable ? 'hover:bg-gray-50' : ''} transition-colors ${onRowClick ? 'cursor-pointer' : ''}`}
              onClick={() => onRowClick?.(row)}
            >
              {columns.map((column) => (
                <td key={column.key} className={column.className}>
                  {column.render 
                    ? column.render(row[column.key], row)
                    : row[column.key]
                  }
                </td>
              ))}
              {renderRowActions && (
                <td className="px-6 py-4 whitespace-nowrap text-right text-sm font-medium">
                  {renderRowActions(row)}
                </td>
              )}
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  );
};

export default Table;