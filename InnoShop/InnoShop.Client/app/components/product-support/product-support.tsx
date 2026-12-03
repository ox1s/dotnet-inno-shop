import './product-support.css';
export function ProductSupport() {
  return (
    <>
      <div className="prompt-container">
        <label className="prompt-label" htmlFor="prompt">Question:</label>
        <input className="prompt-input" type="text" id="prompt" placeholder="Type here..." />
      </div>
    </>
  )
}
